using AxMapWinGIS;
using MapWinGIS;
using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using MapImage = MapWinGIS.Image;

namespace iSpyApplication
{
    public partial class LaserForm : Form
    {
        // for map
        int providerId;
        TileProviders providers;
        // the handle of the layer with markers
        private int myLocationLayer = -1;
        private int targetLayer = -1;

        public LaserForm()
        {
            InitializeComponent();
            MapInit();
        }

        private void MapInit()
        {
            var lat = Properties.Settings.Default.MyLatitude;
            var lng = Properties.Settings.Default.MyLongitude;

            axMap1.Latitude = lat;
            axMap1.Longitude = lng;
            axMap1.CurrentZoom = 15;

            providers = axMap1.Tiles.Providers;
            //providerId = (int)tkTileProvider.ProviderCustom + 1001;

            //providers.Add(providerId, "sat", "http://127.0.0.1:180/iSpy/sat/z{zoom}/{y}/{x}.jpg", tkTileProjection.SphericalMercator, 10, 20);
            axMap1.Tiles.ProviderId = providerId;


            SetupMarker(axMap1, "C:/iSpy/Map/shape/");

            txtMyLat.Text = lat.ToString();
            txtMyLng.Text = lng.ToString();
            insertMyLocationMarkerFromLatLng(lat, lng);

        }

        public void SetupMarker(AxMap axMap1, string dataPath)
        {
            axMap1.Projection = tkMapProjection.PROJECTION_GOOGLE_MERCATOR;
            string myLocationShapePath = dataPath + "my_location.shp";
            if (!File.Exists(myLocationShapePath))
            {
                MessageBox.Show("Couldn't file the file: " + myLocationShapePath);
                return;
            }
            string targetShapePath = dataPath + "target.shp";
            if (!File.Exists(targetShapePath))
            {
                MessageBox.Show("Couldn't file the file: " + targetShapePath);
                return;
            }
            var sf = new Shapefile();
            sf.Open(myLocationShapePath, null);
            myLocationLayer = axMap1.AddLayer(sf, true);
            sf = new Shapefile();
            sf.Open(targetShapePath, null);
            targetLayer = axMap1.AddLayer(sf, true);
            sf = new Shapefile();
            if (!sf.CreateNewWithShapeID("", ShpfileType.SHP_POINT))
            {
                MessageBox.Show("Failed to create shapefile: " + sf.ErrorMsg[sf.LastErrorCode]);
                return;
            }
            myLocationLayer = axMap1.AddLayer(sf, true);
            ShapeDrawingOptions options = sf.DefaultDrawingOptions;
            options.PointType = tkPointSymbolType.ptSymbolPicture;
            options.Picture = this.OpenMarker("my_location_marker.png");
            sf.CollisionMode = tkCollisionMode.AllowCollisions;
            /////
            sf = new Shapefile();
            if (!sf.CreateNewWithShapeID("", ShpfileType.SHP_POINT))
            {
                MessageBox.Show("Failed to create shapefile: " + sf.ErrorMsg[sf.LastErrorCode]);
                return;
            }
            targetLayer = axMap1.AddLayer(sf, true);
            ShapeDrawingOptions options2 = sf.DefaultDrawingOptions;
            options2.PointType = tkPointSymbolType.ptSymbolPicture;
            options2.Picture = this.OpenMarker("marker.png");
            sf.CollisionMode = tkCollisionMode.AllowCollisions;
        }

        // <summary>
        // Opens a marker from the file
        // </summary>
        private MapImage OpenMarker(string filename)
        {
            string path = @"C:\iSpy\Map\" + filename;
            if (!File.Exists(path))
            {
                MessageBox.Show("Can't find the file: " + path);
            }
            else
            {
                MapImage img = new MapImage();
                if (!img.Open(path, ImageType.USE_FILE_EXTENSION, true, null))
                {
                    MessageBox.Show(img.ErrorMsg[img.LastErrorCode]);
                    img.Close();
                }
                else
                    return img;
            }
            return null;
        }

        private void insertMyLocationMarkerFromPixels(int a, int b)
        {
            removeAllMarkers(myLocationLayer);
            insertMarkerFromPixels(a, b, myLocationLayer);
        }

        private void insertTagretMarkerFromLatLng(double lat, double lng)
        {
            removeAllMarkers(targetLayer);
            insertMarkerFromLatLng(lat, lng, targetLayer);
        }

        private void insertMyLocationMarkerFromLatLng(double lat, double lng)
        {
            removeAllMarkers(myLocationLayer);
            insertMarkerFromLatLng(lat, lng, myLocationLayer);
        }



        private void insertMarkerAtLatLng(double lat, double lng, int layer)
        {
            double a = 0, b = 0;
            axMap1.DegreesToPixel(lat, lng, ref a, ref b);
            insertMarkerFromPixels(a, b, layer);
        }

        private void insertMarkerFromPixels(double a, double b, int layer)
        {
            Shapefile sf = axMap1.get_Shapefile(layer);
            Shape shp = new Shape();
            shp.Create(ShpfileType.SHP_POINT);
            MapWinGIS.Point pnt = new MapWinGIS.Point();
            double x = 0.0;
            double y = 0.0;
            axMap1.PixelToProj(a, b, ref x, ref y);
            pnt.x = x;
            pnt.y = y;
            int index = shp.numPoints;
            shp.InsertPoint(pnt, ref index);
            index = sf.NumShapes;
            if (!sf.EditInsertShape(shp, ref index))
            {
                MessageBox.Show("Failed to insert shape: " + sf.ErrorMsg[sf.LastErrorCode]);
                return;
            }
            axMap1.Redraw();
        }

        private void insertMarkerFromLatLng(double lat, double lng, int layer)
        {
            Shapefile sf = axMap1.get_Shapefile(layer);
            Shape shp = new Shape();
            shp.Create(ShpfileType.SHP_POINT);
            MapWinGIS.Point pnt = new MapWinGIS.Point();
            double x = 0.0;
            double y = 0.0;
            axMap1.DegreesToProj(lng, lat, ref x, ref y);
            pnt.x = x;
            pnt.y = y;
            int index = shp.numPoints;
            shp.InsertPoint(pnt, ref index);
            index = sf.NumShapes;
            if (!sf.EditInsertShape(shp, ref index))
            {
                MessageBox.Show("Failed to insert shape: " + sf.ErrorMsg[sf.LastErrorCode]);
                return;
            }
            axMap1.Redraw();

        }

        private void removeAllMarkers(int layer)
        {
            Shapefile sf = axMap1.get_Shapefile(layer);
            sf.EditClear();
        }


        public void AxMap1MouseDownEvent2(object sender, _DMapEvents_MouseDownEvent e)
        {
            if (e.button == 1)          // left button
            {
                double a = 0;
                double b = 0;
                axMap1.PixelToDegrees(e.x, e.y, ref a, ref b);
                txtMyLat.Text = b.ToString();
                txtMyLng.Text = a.ToString();
                insertMyLocationMarkerFromPixels(e.x, e.y);
                cancelLocationSelection();

            }
        }

        private void cancelLocationSelection()
        {
            axMap1.MouseDownEvent -= AxMap1MouseDownEvent2;
            axMap1.CursorMode = tkCursorMode.cmPan;
            axMap1.MapCursor = tkCursor.crsrMapDefault;
            button5.Checked = false;
            button5.Text = "Set From Map";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var form = new SetCurrentLocationDialog();
            if (form.ShowDialog() == DialogResult.OK)
            {
                txtMyLat.Text = form.latitude.ToString();
                txtMyLng.Text = form.longitude.ToString();
                insertMyLocationMarkerFromLatLng(form.latitude, form.longitude);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (button5.Checked)
            {
                button5.Text = "Cancel";
                axMap1.CursorMode = tkCursorMode.cmNone;
                axMap1.MapCursor = tkCursor.crsrCross;
                axMap1.MouseDownEvent += AxMap1MouseDownEvent2;
                axMap1.Focus();
                axMap1.LostFocus += Button5_LostFocus;
            }
            else
            {
                cancelLocationSelection();
            }
        }

        private void Button5_LostFocus(object sender, EventArgs e)
        {
            if (!button5.Focused) cancelLocationSelection();
        }
        public void resualt()
        {
            //while(true)
            {

            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            double distance = 0;
            String result = "";
            String Fire = "";
            if (txtMyLat.Text == "0.0" || txtMyLng.Text == "0.0")
            {
                MessageBox.Show("Please set your current location first.");
                return;
            }



            Connection_DC.LASER_TX.Send(PTZ_DC.StringToByteArray("0203"));
            Thread.Sleep(500);
            Connection_DC.LASER_RX.Send(PTZ_DC.StringToByteArray("0100"));

            result = Connection_DC.Receive(Connection_DC.LASER_RX);
            Fire = Connection_DC.GetBetween((result), "80", "ff");
            Console.WriteLine(result);
            if (Fire.Length > 1)
                distance = Convert.ToDouble(int.Parse(Fire.Substring(0, Fire.Length - 1), System.Globalization.NumberStyles.AllowHexSpecifier));
            else
                distance = 0;

            var lat = double.Parse(txtMyLat.Text);
            var lng = double.Parse(txtMyLng.Text);
            if (distance > 0)
            {
                txtDistance.Text = distance.ToString();
            }
            else
            {
                txtDistance.Text = "No Target";
            }
            var azimuth = getAzimuth();
            double R = 6371; //#Radius of the Earth (Or 6378.1?)
            double brng = -(azimuth - 90) * Math.PI / 180; // #Bearing is degrees converted to radians.
            double d = distance / 1000; // #Distance in km
            Console.WriteLine(d);
            //#lat2  52.20444 - the lat result I'm hoping for
            //#lon2  0.36056 - the long result I'm hoping for.

            double lon1 = lat * Math.PI / 180; //#Current lat point converted to radians
            double lat1 = lng * Math.PI / 180; // #Current long point converted to radians

            double lat2 = Math.Asin(Math.Sin(lat1) * Math.Cos(d / R) + Math.Cos(lat1) * Math.Sin(d / R) * Math.Cos(brng));

            double lng2 = lon1 + Math.Atan2(Math.Sin(brng) * Math.Sin(d / R) * Math.Cos(lat1), Math.Cos(d / R) - Math.Sin(lat1) * Math.Sin(lat2));

            lat2 = lat2 * 180 / Math.PI;
            lng2 = lng2 * 180 / Math.PI;


            insertTagretMarkerFromLatLng(lng2, lat2);

            txtAngle.Text = azimuth.ToString();
            txtTargetLat.Text = lat2.ToString();
            txtTargetLng.Text = lng2.ToString();

            Thread.Sleep(100);

        }

        private void LaserForm_Load(object sender, EventArgs e)
        {

        }

        private void LaserForm_Closing(object sender, EventArgs e)
        {
            if (txtMyLat.Text != "" && txtMyLng.Text != "")
            {
                Properties.Settings.Default.MyLatitude = float.Parse(txtMyLat.Text);
                Properties.Settings.Default.MyLongitude = float.Parse(txtMyLng.Text);
                Properties.Settings.Default.Save();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private double getAzimuth()
        {
            double b = ObjectRead.north;
            double a = ObjectRead.azmith;
            double c = a >= b ? (a - b) : (a + 360 - b);
            //return c ;
            return c;
        }
    }
}
