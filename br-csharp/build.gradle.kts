tasks.register("assembleInstaller") {
    description = ""
    dependsOn(":core:shadowJar", ":core:createInstallerBundle")
    doLast {
        val buildBootstrap = ProcessBuilder("dotnet","build","bootstrap").redirectErrorStream(true).directory(rootDir.resolve("br-csharp"))
        val pubBootstrap = ProcessBuilder("dotnet","publish","bootstrap", "-o \"\\installer\\assets\\bootstrap\"").redirectErrorStream(true).directory(rootDir.resolve("br-csharp"))
        val buildInstaller = ProcessBuilder("dotnet","build","installer").redirectErrorStream(true).directory(rootDir.resolve("br-csharp"))


        val bb = buildBootstrap.start()
        bb.inputStream.transferTo(System.out)
        bb.waitFor(15, TimeUnit.SECONDS)
        println("Built bootstrap...")
        val pb = pubBootstrap.start()
        pb.inputStream.transferTo(System.out)
        pb.waitFor(15, TimeUnit.SECONDS)
        println("Published bootstrap...")
        val bi = buildInstaller.start()
        bi.inputStream.transferTo(System.out)
        bi.waitFor(15, TimeUnit.SECONDS)
        println("Built installer...")
    }
}