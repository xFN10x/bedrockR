val strVersion = providers.gradleProperty("strVersion").get()
val winVer = providers.gradleProperty("winVer").get()
val numVer = providers.gradleProperty("numVer").get()
var installerVer = providers.gradleProperty("installerVer").get()

tasks.register("assembleInstaller") {
    description = ""
    dependsOn(":core:shadowJar", ":core:createInstallerBundle")
    doLast {
        val buildBootstrap = ProcessBuilder("dotnet","build","bootstrap").redirectErrorStream(true).directory(rootDir.resolve("br-csharp"))
        val pubBootstrap = ProcessBuilder("dotnet","publish","bootstrap", "-o","installer\\assets\\bootstrap\\").redirectErrorStream(true).directory(rootDir.resolve("br-csharp"))
        val addIconsToBoostrap = ProcessBuilder(rootDir.resolve("br-csharp").resolve("InsertIcons.exe").absolutePath,"installer/assets/bootstrap/bootstrap.exe","bootstrap/icons/").redirectErrorStream(true).directory(rootDir.resolve("br-csharp"))
        val buildInstaller = ProcessBuilder("dotnet","build","installer").redirectErrorStream(true).directory(rootDir.resolve("br-csharp"))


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
    dependsOn(":br-csharp:assembleInstaller")
    doLast {
        val publishCmd = ProcessBuilder("dotnet","publish","installer", "-o","build\\").redirectErrorStream(true).directory(rootDir.resolve("br-csharp"))
        val pi = publishCmd.start()
        pi.inputStream.transferTo(System.out)
        pi.waitFor(15, TimeUnit.SECONDS)
        if (pi.exitValue() != 0) throw GradleException("Failed to publish installer.")
        println("Publishing installer...")
    }
}