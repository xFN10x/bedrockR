tasks.register("assembleInstaller") {
    description = ""
    dependsOn(":core:shadowJar", ":core:createInstallerBundle")
    doLast {
        val buildBootstrap = ProcessBuilder("dotnet","build","bootstrap").redirectErrorStream(true).directory(rootDir.resolve("br-csharp"))
        val pubBootstrap = ProcessBuilder("dotnet","publish","bootstrap", "-o","installer\\assets\\bootstrap\\").redirectErrorStream(true).directory(rootDir.resolve("br-csharp"))
        val addIconsToBoostrap = ProcessBuilder("InsertIcons.exe","installer/assets/icons/wpf_fs.ico;installer/assets/icons/bp_fs.ico").redirectErrorStream(true).directory(rootDir.resolve("br-csharp"))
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



        val bi = buildInstaller.start()
        bi.inputStream.transferTo(System.out)
        bi.waitFor(15, TimeUnit.SECONDS)
        if (bi.exitValue() != 0) throw GradleException("Failed to build installer.")
        println("Built installer...")
    }
}