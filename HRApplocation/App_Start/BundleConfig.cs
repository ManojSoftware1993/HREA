using System.Web;
using System.Web.Optimization;

namespace HRApplocation
{
    public class BundleConfig
    {
        // For more information on Bundling, visit http://go.microsoft.com/fwlink/?LinkId=254725
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.IgnoreList.Clear();
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"
                        ));

            bundles.Add(new ScriptBundle("~/bundles/jqueryui").Include(
                        "~/Scripts/jquery-ui-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.unobtrusive*",
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/Scripts/js").Include(
                     "~/Scripts/CommonScript.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include("~/Content/Site.css",
             "~/Content/style.css",
             "~/Content/demo.css",
             "~/Content/jquery-ui-1.12.1.css"
            ));

            bundles.Add(new StyleBundle("~/Content/themes/base/css").Include(
                        "~/Content/themes/base/jquery.ui.core.css",
                        "~/Content/themes/base/jquery.ui.resizable.css",
                        "~/Content/themes/base/jquery.ui.selectable.css",
                        "~/Content/themes/base/jquery.ui.accordion.css",
                        "~/Content/themes/base/jquery.ui.autocomplete.css",
                        "~/Content/themes/base/jquery.ui.button.css",
                        "~/Content/themes/base/jquery.ui.dialog.css",
                        "~/Content/themes/base/jquery.ui.slider.css",
                        "~/Content/themes/base/jquery.ui.tabs.css",
                        "~/Content/themes/base/jquery.ui.datepicker.css",
                        "~/Content/themes/base/jquery.ui.progressbar.css",
                        "~/Content/themes/base/jquery.ui.theme.css"));

            //bundles.Add(new StyleBundle("~/dist/css").Include(
            //    "~/dist/css/AdminLTE.css",

            //    "~/dist/css/allskin.css"

            //    ));
            bundles.Add(new StyleBundle("~/Content").Include(
                          "~/Content/bootstrap.css",
                          "~/ContentSite.css"
                          ));

            bundles.Add(new StyleBundle("~/font-awesome-4.7.0/font-awesome-4.7.0/css").Include(
                "~/font-awesome-4.7.0/font-awesome-4.7.0/css/font-awesome.min.css",
                "~/font-awesome-4.7.0/icons/ionicons.min.css"
                ));
            bundles.Add(new StyleBundle("~/AdminLTE-2.3.7/css").Include(
               "~/AdminLTE-2.3.7/bootstrap/css/bootstrap.css",
                "~/AdminLTE-2.3.7/plugins/select2/select2.css",
                      "~/AdminLTE-2.3.7/plugins/datatables/jquery.dataTables.css",
                      "~/AdminLTE-2.3.7/plugins/datatables/dataTables.bootstrap.css",

                       "~/AdminLTE-2.3.7/dist/css/AdminLTE.css",
                       "~/AdminLTE-2.3.7/dist/css/skins/_all-skins.css",
                       "~/AdminLTE-2.3.7/plugins/morris/morris.css",
                       "~/AdminLTE-2.3.7/plugins/datepicker/datepicker3.css"

       ));

            bundles.Add(new ScriptBundle("~/AdminLTE-2.3.7/jquery").Include(
                "~/AdminLTE-2.3.7/plugins/jQuery/jquery-2.2.3.js",
                "~/AdminLTE-2.3.7/bootstrap/js/bootstrap.js",
                "~/AdminLTE-2.3.7/plugins/slimScroll/jquery.slimscroll.js",
                "~/AdminLTE-2.3.7/plugins/fastclick/fastclick.js",
                "~/AdminLTE-2.3.7/dist/js/app.js",
                "~/AdminLTE-2.3.7/plugins/select2/select2.full.js",
                "~/AdminLTE-2.3.7/plugins/select2/select2.js",
                "~/AdminLTE-2.3.7/dist/js/demo.js",
                "~/AdminLTE-2.3.7/plugins/input-mask/jquery.inputmask.js",
                "~/AdminLTE-2.3.7/plugins/input-mask/jquery.inputmask.extensions.js",
                "~/AdminLTE-2.3.7/plugins/input-mask/jquery.inputmask.date.extensions.js",

                "~/AdminLTE-2.3.7/plugins/datatables/jquery.dataTables.js",
                "~/AdminLTE-2.3.7/plugins/datatables/dataTables.bootstrap.js",
                "~/AdminLTE-2.3.7/plugins/datepicker/bootstrap-datepicker.js"
                ));

            BundleTable.EnableOptimizations = true;


        }
    }
}