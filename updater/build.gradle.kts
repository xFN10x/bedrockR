plugins {
    application
    java
    id("com.gradleup.shadow") version "9.6.1"
}

repositories {
    mavenCentral()
}

dependencies {
    implementation("com.google.code.gson:gson:2.15.0")
    implementation("com.formdev:flatlaf:3.8")

    implementation("commons-io:commons-io:2.22.0")

    compileOnly("org.jetbrains:annotations:26.1.0")
}
