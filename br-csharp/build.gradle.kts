import org.apache.tools.ant.util.FileUtils
import java.nio.file.Files
import java.nio.file.Paths

val strVersion = providers.gradleProperty("strVersion").get()
val winVer = providers.gradleProperty("winVer").get()
val numVer = providers.gradleProperty("numVer").get()
var installerVer = providers.gradleProperty("installerVer").get()

fun prob(vararg command: String): ProcessBuilder {
    return ProcessBuilder(*command).redirectErrorStream(true).directory(rootDir.resolve("br-csharp"));
}

tasks.register("assembleInstaller") {
    description = ""
    dependsOn(":core:shadowJar", ":core:createInstallerBundle")
    doLast {
        val buildBootstrap = prob("dotnet","build","bootstrap")
        val pubBootstrap = prob("dotnet","publish","bootstrap", "-o","installer\\assets\\bootstrap\\")
        val addIconsToBoostrap = prob(rootDir.resolve("br-csharp").resolve("InsertIcons.exe").absolutePath,"installer/assets/bootstrap/bootstrap.exe","bootstrap/icons/")
        val buildInstaller = prob("dotnet","build","installer")


        val bb = buildBootstrap.start()
        bb.inputStream.transferTo(System.out)
        bb.waitFor(15, TimeUnit.SECONDS)
        if (bb.exitValue() != 0) throw GradleException("Failed to build bootstrap.")
        println("Built bootstrap...")

        val pb = pubBootstrap.start()
        pb.inputStream.transferTo(System.out)
        pb.waitFor(15, TimeUnit.SECONDS)
        if (pb.exitValue() != 0) throw GradleException("Failed to publish bootstrap.")
        println("Published bootstrap...")

        val aditb = addIconsToBoostrap.start()
        aditb.inputStream.transferTo(System.out)
        aditb.waitFor(15, TimeUnit.SECONDS)
        if (aditb.exitValue() != 0) throw GradleException("Failed to add icons")
        println("Added icons to boostrap...")

        val bi = buildInstaller.start()
        bi.inputStream.transferTo(System.out)
        bi.waitFor(15, TimeUnit.SECONDS)
        if (bi.exitValue() != 0) throw GradleException("Failed to build installer.")
        println("Built installer...")
    }
}
tasks.register("packageInstaller") {
    description = ""
    dependsOn(":br-csharp:assembleInstaller")
    doLast {
        println("Publishing installer...")
        val publishCmd = prob("dotnet","publish","installer", "-o","build\\win-installer\\", "-p:AssemblyName=bedrockR-${strVersion}-installer")
        val pi = publishCmd.start()
        pi.inputStream.transferTo(System.out)
        pi.waitFor(15, TimeUnit.SECONDS)
        if (pi.exitValue() != 0) throw GradleException("Failed to publish installer.")
        Files.move(Paths.get("build\\win-installer\\installer.exe"),Paths.get("build\\win-installer\\bedrockR-${strVersion}-installer"))
        println("Published installer.")
    }
}

tasks.register("packagePortableWin") {
    description = ""
    dependsOn(":br-csharp:copyJdkToPortableWin",":br-csharp:copyJarToPortableWin")
    doLast {
        val pubBootstrap = prob("dotnet","publish","bootstrap", "-o","build\\win-portable\\")
        println("Publishing bootstrap...")
        val pb = pubBootstrap.start()
        pb.inputStream.transferTo(System.out)
        pb.waitFor(15, TimeUnit.SECONDS)
        if (pb.exitValue() != 0) throw GradleException("Failed to publish bootstrap.")
        println("Published bootstrap.")

    }
}

tasks.register<Copy>("copyJdkToPortableWin") {
    description = ""
    dependsOn(":core:shadowJar")
    from(System.getProperty("java.home"))
    into(rootDir.resolve("br-csharp/build/win-portable/jdk"))
}

tasks.register<Copy>("copyJarToPortableWin") {
    description = ""
    dependsOn(":core:shadowJar")
    from(rootDir.resolve("core/build/builtJars/bedrockR-${strVersion}.jar"))
    into(rootDir.resolve("br-csharp/build/win-portable/bin/"))
    rename("bedrockR-${strVersion}.jar", "bedrockR.jar")
}

tasks.register<Copy>("copyJdkToPortableLinux") {
    description = ""
    from(System.getProperty("java.home"))
    into(rootDir.resolve("br-csharp/build/lin-portable/jdk"))
}

tasks.register<Copy>("copyJarToPortableLixus") {
    description = ""
    from(rootDir.resolve("core/build/builtJars/bedrockR-${strVersion}.jar"))
    into(rootDir.resolve("br-csharp/build/lin-portable/bin"))
}