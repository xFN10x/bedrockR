import com.github.jengelman.gradle.plugins.shadow.tasks.ShadowJar
import org.apache.commons.io.FileUtils
import org.codehaus.plexus.archiver.util.DefaultFileSet
import org.codehaus.plexus.archiver.zip.ZipArchiver
import java.nio.file.Files
import java.nio.file.Paths
import java.nio.file.StandardCopyOption
import java.util.zip.DeflaterOutputStream
import java.util.zip.ZipOutputStream
import kotlin.io.path.pathString

plugins {
    application
    java
    `java-library`
    `maven-publish`

    id("com.gradleup.shadow") version "9.6.1"
    id("org.graalvm.buildtools.native") version "1.1.18"
}


repositories {
    mavenCentral()
    maven { url = uri("https://jitpack.io") }
}

val strVersion = providers.gradleProperty("strVersion").get()
val winVer = providers.gradleProperty("winVer").get()
val numVer = providers.gradleProperty("numVer").get()
var installerVer = providers.gradleProperty("installerVer").get()

buildscript {
    repositories {
        mavenCentral()
    }

    dependencies {
        classpath("org.codehaus.plexus:plexus-archiver:4.16.1")
    }
}

dependencies {
    implementation("org.codehaus.plexus:plexus-archiver:4.16.1")
    implementation("com.google.guava:guava:33.8.0-jre")

    api("com.google.code.gson:gson:2.15.0")
    implementation("com.formdev:flatlaf:3.8")

    implementation("commons-io:commons-io:2.22.0")
    api("org.apache.commons:commons-lang3:3.21.0")

    //update to the new nullable... for some reason (idk why it wont work when updaing guava)
    compileOnly("jakarta.annotation:jakarta.annotation-api:3.0.0")
    compileOnly("org.jetbrains:annotations:26.1.0")
    implementation("com.github.Querz:NBT:6.1")
}

java {
    withJavadocJar()
    withSourcesJar()
    toolchain {
        languageVersion = JavaLanguageVersion.of(25)
    }
}

application {
    mainClass = "fn10.bedrockr.Launcher"
}

tasks.register("createInstallerBundle") {
    description = "Zip the JDK, and bedrockR into br-csharp/installer/assets/bundle, along with a json file. Make sure to run this before publishing the installer."
    dependsOn("shadowJar")
    doLast {
        val bundleExportPath = rootDir.resolve("br-csharp/installer/assets/bundle").toPath()
        Files.createDirectories(bundleExportPath)
        val jdkLoc = System.getProperty("java.home");
        logger.quiet("Creating installer resources, with jdk at: ${jdkLoc}")
        val json = """
        {
            "version": "$strVersion",
            "winVer": "$winVer",
            "jdkLevel": 25,
            "installerVer": $installerVer,
            "numVer": $numVer
        }
        """.trimIndent()

        FileUtils.write(
            File("${bundleExportPath.pathString}/data.json"), json,
            Charsets.UTF_8
        )

        // Now zip the jdk.
        val jdkArchiver = ZipArchiver()
        jdkArchiver.destFile = File("${bundleExportPath.pathString}/jdk.zip")
        jdkArchiver.addFileSet(DefaultFileSet.fileSet(File(jdkLoc)))
        jdkArchiver.createArchive()

        Files.copy(File("${layout.buildDirectory.get()}/builtJars/bedrockR-$strVersion.jar").toPath(), File("${bundleExportPath.pathString}/bedrockR.jar").toPath(),
            StandardCopyOption.REPLACE_EXISTING)
    }
}

tasks.named<ShadowJar>("shadowJar") {
    archiveBaseName = "bedrockR"
    archiveVersion = strVersion
    destinationDirectory = layout.buildDirectory.dir("builtJars")
    archiveClassifier = ""
}

tasks.javadoc {
    if (JavaVersion.current().isJava9Compatible) {
        (options as StandardJavadocDocletOptions).addBooleanOption("html5", true)
    }
}

tasks.withType<Jar> {
    duplicatesStrategy = DuplicatesStrategy.EXCLUDE
    exclude("pdn/**")
}

val mavenJar = tasks.register<Jar>("mavenJar") {
    description = "Create a jar with only cross-platform code."
    destinationDirectory = layout.buildDirectory.dir("mavenLibs")

    from(sourceSets.main.get().output)

    exclude("fn10/bedrockr/Launcher**")
    exclude("fn10/bedrockr/ui/**")
}


publishing {
    publications {
        create<MavenPublication>("mavenJava") {
            artifactId = "bedrockr"
            groupId = "dev.xplate"
            version = strVersion
            artifact(tasks.named<Jar>("mavenJar"))
            artifact(tasks.named<Jar>("sourcesJar"))
            artifact(tasks.named<Jar>("javadocJar"))
            versionMapping {
                usage("java-api") {
                    fromResolutionOf("runtimeClasspath")
                }
                usage("java-runtime") {
                    fromResolutionResult()
                }
            }
            pom {
                name = "bedrockR"
                description = "The libraries for bedrockR, an addon maker for minecraft bedrock."
                url = "https://bedrockr.xplate.dev"
                licenses {
                    license {
                        name = "GNU GENERAL PUBLIC LICENSE v3"
                        url = "https://github.com/xFN10x/bedrockR/tree/master?tab=GPL-3.0-1-ov-file"
                    }
                }
                developers {
                    developer {
                        id = "fn10"
                        name = "xFN10x"
                    }
                }
            }
        }
    }
}