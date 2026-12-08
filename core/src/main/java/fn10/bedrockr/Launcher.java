package fn10.bedrockr;

import com.formdev.flatlaf.FlatLaf;
import com.formdev.flatlaf.util.SystemInfo;
import com.google.gson.JsonObject;
import fn10.bedrockr.addons.element.elementSources.SourceWorkspaceFile;
import fn10.bedrockr.addons.element.elementFiles.WorkspaceFile;
import fn10.bedrockr.addons.element.interfaces.ElementSource;
import fn10.bedrockr.ui.RLoadingScreen;
import fn10.bedrockr.ui.util.ImageUtilities;
import fn10.bedrockr.utils.LoggingOutputStream;
import fn10.bedrockr.utils.RFileOperations;
import fn10.bedrockr.utils.SettingsFile;
import fn10.bedrockr.utils.Theme;
import fn10.bedrockr.utils.net.JavaHTTPNetworkHandler;
import fn10.bedrockr.utils.logging.RLogFilter;
import fn10.bedrockr.utils.logging.RLogFormatter;
import fn10.bedrockr.utils.logging.RLogHandler;
import fn10.bedrockr.ui.RLaunchPage;
import fn10.bedrockr.ui.RSplashScreen;
import fn10.bedrockr.ui.RWorkspace;
import fn10.bedrockr.ui.util.ErrorShower;
import fn10.bedrockr.utils.net.VanillaAtlases;
import org.apache.commons.lang3.tuple.Triple;

import javax.imageio.ImageIO;
import javax.swing.*;
import java.awt.*;
import java.awt.event.FocusEvent.Cause;
import java.io.File;
import java.io.IOException;
import java.io.InputStream;
import java.io.PrintStream;
import java.net.URI;
import java.nio.file.Paths;
import java.text.MessageFormat;
import java.util.logging.FileHandler;
import java.util.logging.Handler;
import java.util.logging.Level;
import java.util.logging.Logger;

public class Launcher {

    public static Image ICON;

    public static Dimension LAUNCH_WINDOW_SIZE = new Dimension(600, 400);
    private static boolean setuplogging = false;
    public final static JavaHTTPNetworkHandler NETWORK_HANDLER = new JavaHTTPNetworkHandler();

    public static void main(String[] args) {
        SettingsFile settings = SettingsFile
                .load();
        boolean showLaunchWindow = true;

        if (settings.hardwareAccel) System.setProperty("sun.java2d.opengl", "true");
        RFileOperations.LOG.info("Initializing bedrockR...");
        try (final InputStream stream = Launcher.class.getResourceAsStream("/ui/Icon_huge.png")) {
            if (stream != null)
                ICON = ImageIO.read(stream);
        } catch (Exception e) {
            RFileOperations.LOG.log(java.util.logging.Level.SEVERE, "Exception thrown", e);
        }
        RSplashScreen loading = new RSplashScreen();
        loading.ProgressText.setText("Initializing...");
        RFileOperations.init(ImageUtilities.ImgHandler, NETWORK_HANDLER);

        loading.ProgressText.setText("Loading settings...");

        if (!setuplogging) {
            // set up logging
            loading.ProgressText.setText("Setting up logging...");

            String logloc = RFileOperations.getBaseDirectory("logs").toPath().resolve("bedrockR-log-"
                    + System.currentTimeMillis() + ".log").toString();

            for (var h : RFileOperations.LOG.getHandlers()) {
                RFileOperations.LOG.removeHandler(h);
                h.close();
            }
            RFileOperations.LOG.setUseParentHandlers(false);
            RFileOperations.LOG.setLevel(Level.FINE);
            RFileOperations.LOG.addHandler(new RLogHandler());
            Logger.getLogger("javafx").addHandler(new RLogHandler());
            System.setOut(new PrintStream(new LoggingOutputStream(RFileOperations.LOG, Level.INFO)));
            System.setErr(new PrintStream(new LoggingOutputStream(RFileOperations.LOG, Level.SEVERE)));
            // try to add file handler
            try {
                Handler fileHandler = new FileHandler(logloc, 20000000, 1, true);
                fileHandler.setFormatter(new RLogFormatter());
                fileHandler.setFilter(new RLogFilter());
                RFileOperations.LOG.addHandler(fileHandler);
            } catch (SecurityException | IOException e) {
                RFileOperations.LOG.log(java.util.logging.Level.SEVERE, "Exception thrown", e);
            }

            Runtime.getRuntime().addShutdownHook(new Thread() {
                public void run() {
                    for (var h : RFileOperations.LOG.getHandlers()) {
                        h.close();
                    }
                }
            });
            // log stuff
            if (RFileOperations.isPrereleaseVersion())
                RFileOperations.LOG.warning("----PRE-RELEASE VERSION, EXPECT ISSUES----");
            RFileOperations.LOG.info("Logging to " + logloc);
            RFileOperations.LOG.info("Base Path: " + RFileOperations.getBaseDirectory().getAbsolutePath());
            if (args.length != 0)
                RFileOperations.LOG.info("Launch Args: " + String.join(",", args));
            RFileOperations.LOG.info(MessageFormat.format("bedrockR version: {0} ({1}), Java version: {2}, JVM: {3}, OS: {4}",
                    RFileOperations.VERSION,
                    RFileOperations.SEM_VERSION,
                    Runtime.version(),
                    System.getProperty("java.vm.name"),
                    System.getProperty("os.name")));

            Thread.setDefaultUncaughtExceptionHandler((t, e) ->
                    RFileOperations.LOG.log(Level.WARNING, "Uncaught Exception!", e));

            setuplogging = true;
        }
        // setup theme
        loading.ProgressText.setText("Setting up theme...");
        FlatLaf.registerCustomDefaultsSource("laf");
        if (SystemInfo.isLinux) {
            JFrame.setDefaultLookAndFeelDecorated(true);
            JDialog.setDefaultLookAndFeelDecorated(true);
        }
        try {
            Theme.getThemeFromName(settings.theme).setupTheme();
        } catch (Exception e) {
            RFileOperations.LOG.log(java.util.logging.Level.SEVERE, "Exception thrown", e);
            ErrorShower.showError(loading, "failed to load theme/font " + e.getMessage(), "FlatLaf Error / Font Error",
                    e);
        }

        

        /*loading.ProgressText.setText("Setting up Blockly...");
        try {
            CountDownLatch latch = new CountDownLatch(1);
            Platform.setImplicitExit(false);
            Platform.startup(() -> {
                try {
                    WebEngine webEngine = new WebEngine();
                    BLOCKLY_MINI_WEBENGINE = webEngine;
                    webEngine.getLoadWorker().stateProperty().addListener(
                            new ChangeListener<Worker.State>() {
                                {
                                    LOG.info("CHANGE LISTIENER STARTED");
                                }

                                @Override
                                public void changed(
                                        ObservableValue<? extends javafx.concurrent.Worker.State> observable,
                                        javafx.concurrent.Worker.State oldValue,
                                        javafx.concurrent.Worker.State newValue) {
                                    if (newValue == Worker.State.SUCCEEDED) {
                                        // when its loaded, add a referance to java
                                        webEngine
                                                .executeScript(
                                                        RFileOperations.readResourceAsString("/blockly/blockly.js"));
                                        latch.countDown();
                                    } else if (newValue == Worker.State.FAILED) {
                                        Exception ex = new Exception("Blockly pane failed to load.");

                                        fn10.bedrockr.Launcher.LOG.log(java.util.logging.Level.SEVERE,
                                                "Exception thrown", ex);
                                        ErrorShower.showError(loading, "Blockly Pane failed to load.", ex);
                                        latch.countDown();
                                    } else {
                                        Launcher.LOG.warning("Unknown state: " + newValue);
                                    }
                                }
                            });
                    LOG.warning("LOADING: " + RFileOperations.readResourceAsString("/blockly/blockly-minimized.html"));
                    webEngine.loadContent(RFileOperations.readResourceAsString("/blockly/blockly-minimized.html"));
                } catch (Exception e) {
                    fn10.bedrockr.Launcher.LOG.log(java.util.logging.Level.SEVERE, "Exception thrown", e);
                }
            });
            try {
                if (!latch.await(10000, TimeUnit.MILLISECONDS)) {
                    loading.setAlwaysOnTop(false);
                    JOptionPane.showMessageDialog(loading,
                            "Failed to load blockly; you will not be able to build scripts!", "Blockly Error",
                            JOptionPane.ERROR_MESSAGE);
                }
            } catch (InterruptedException e) {
                fn10.bedrockr.Launcher.LOG.log(java.util.logging.Level.SEVERE, "Exception thrown", e);
            }
        } catch (Exception e) {
            // this throws if javafx is already started. idk how to check if it is
        }*/
        // region Network init
        if (NETWORK_HANDLER.isOnline()) {
            //region Check for updates
            loading.ProgressText.setText("Checking for updates...");
            try {
                Triple<Boolean, String, String> upToDateInfo = NETWORK_HANDLER.upToDate();
                if (!upToDateInfo.getLeft()) {
                    int op = JOptionPane.showConfirmDialog(loading, upToDateInfo.getMiddle(),
                            "Version out of date (" + upToDateInfo.getRight() + " > " + RFileOperations.VERSION
                                    + ")",
                            JOptionPane.YES_NO_OPTION);
                    if (op == JOptionPane.YES_OPTION) {
                        Desktop.getDesktop().browse(new URI("https://bedrockr.xplate.dev/download"));
                        System.exit(0);
                    }
                }
            } catch (Exception e) {
                RFileOperations.LOG.log(java.util.logging.Level.SEVERE, "Exception thrown", e);
            }
            // endregion
            // region Download Block Textures
            loading.ProgressText.setText("Downloading Block textures...");
            try {
                JsonObject latestJson = NETWORK_HANDLER.getJSON("https://api.github.com/repos/PrismarineJS/minecraft-data/releases/latest");
                if (latestJson == null) {
                    throw new IOException("Failed to get PrismarineJS release.");
                }
                if (!VanillaAtlases.exists("block")
                        || settings.LastTimeBlockTexturesCachedPrismarineJSMCDataVersionID != latestJson.get("id").getAsLong()) {
                    VanillaAtlases.downloadAtlas("block", v -> {
                        loading.ProgressText.setText("Downloading Block textures... ( " + (v.getLeft() / v.getRight() * 100) + "% )");
                    });
                    settings.LastTimeBlockTexturesCachedPrismarineJSMCDataVersionID = latestJson.get("id").getAsLong();
                    settings.save();
                }
            } catch (Exception e) {
                ErrorShower.exception(loading, "Block texture download error.", e);
            }
            // endregion
            // region Download Block Textures
            loading.ProgressText.setText("Downloading Vanilla info...");
            NETWORK_HANDLER.downloadVanillaInfo(RFileOperations.PICKABLE_VERSIONS[0]);
            // endregion
        }
        // endregion

        loading.ProgressText.setText("Checking arguments...");
        for (int i = 0; i < args.length; i++) {
            String arg = args[i];
            if (arg.startsWith(">")) {
                switch (arg) {
                    case ">wpf":
                        File file;
                        if ((file = Paths.get(args[i + 1]).toFile()).exists()) {
                            if (file.getPath().endsWith(RFileOperations.WPFFILENAME)) {
                                try {
                                    RWorkspace.openWorkspace(loading, ElementSource.getSourceFromJSON(RFileOperations.readStr(file.toPath()), SourceWorkspaceFile.class, WorkspaceFile.class));
                                    showLaunchWindow = false;
                                } catch (IOException e) {
                                    RFileOperations.LOG.log(java.util.logging.Level.SEVERE, "Exception thrown", e);
                                    JOptionPane.showMessageDialog(loading, "Couldn't open up that WPF file!");
                                }
                            }
                        }
                        break;
                }
            }
        }


        if (settings.shareElementAndWorkspaceData == null) {
            int input = JOptionPane.showOptionDialog(loading,
                    "<html> Would you like to share your created elements, and workspaces to the bedrockR Website?<br /><br />The following data will be shared with each workspace creation, and element creation:<ul><li>Your element's creation date</li><li>Your workspace's creation date</li><li>Your workspace's name</li><li>This version of bedrockR ("
                            + RFileOperations.VERSION
                            + ")</li></ul><br /> <b>This data is only shared once; on the creation of the target element/workspace</b> <br/><br/>This data is used for examples, and showcasing bedrockR's capibilitys.</html>",
                    "Share Element & Workspace Data", JOptionPane.YES_NO_OPTION, JOptionPane.QUESTION_MESSAGE, null,
                    new String[]{"Yes", "No"}, "Yes");

            settings.shareElementAndWorkspaceData = input == 0;
        }
        if (settings.shareExtraData == null) {
            int input = JOptionPane.showOptionDialog(loading,
                    "<html> Would you like to share extra data about your elements? That data being: <ul><li>Your element's data (all values of all fields)</li><li>Your workspace's data (name, description, and more)</li></ul><br /> <b>This data is only shared once; on the creation of the target element/workspace</b> <br/><br/>This data is used for examples, and showcasing bedrockR's capibilitys.</html>",
                    "Share Extra Data", JOptionPane.YES_NO_OPTION, JOptionPane.QUESTION_MESSAGE, null,
                    new String[]{"Yes", "No"}, "Yes");

            settings.shareExtraData = input == 0;
        }
        settings.save();
// open app, don't do anything after this because if you are opening a workspace file directly, it wont get called
        loading.ProgressText.setText("Launching...");
        if (showLaunchWindow) {
            RLaunchPage launch = new RLaunchPage(LAUNCH_WINDOW_SIZE);
            SwingUtilities.invokeLater(() -> {
                launch.setVisible(true);
                loading.setVisible(false);
                launch.requestFocus(Cause.ACTIVATION);
            });
            if (RFileOperations.isPrereleaseVersion())
                JOptionPane.showMessageDialog(launch, "<html>This version of bedrockR is a <b>pre-release</b> version, so expect issues. <br/><br/> And if you can, please report bugs on Github. <i>(a3.0PRE REV2)</i></html>", "Pre-release version warning", JOptionPane.WARNING_MESSAGE);

        }
    }
}
