using ProjectDL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;

namespace CODashboard
{
    public partial class sitemapgenerator : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        [XmlRoot("urlset", Namespace = "http://www.sitemaps.org/schemas/sitemap/0.9")]
        public class Sitemap
        {
            private ArrayList map;

            public Sitemap()
            {
                map = new ArrayList();
            }

            [XmlElement("url")]
            public Location[] Locations
            {
                get
                {
                    Location[] items = new Location[map.Count];
                    map.CopyTo(items);
                    return items;
                }
                set
                {
                    if (value == null)
                        return;
                    Location[] items = (Location[])value;
                    map.Clear();
                    foreach (Location item in items)
                        map.Add(item);
                }
            }

            public int Add(Location item)
            {
                return map.Add(item);
            }
        }

        // Items in the shopping list
        public class Location
        {
            public enum eChangeFrequency
            {
                always,
                hourly,
                daily,
                weekly,
                monthly,
                yearly,
                never
            }

            [XmlElement("loc")]
            public string Url { get; set; }

            [XmlElement("changefreq")]
            public eChangeFrequency? ChangeFrequency { get; set; }
            public bool ShouldSerializeChangeFrequency() { return ChangeFrequency.HasValue; }

            [XmlElement("lastmod")]
            public DateTime? LastModified { get; set; }
            public bool ShouldSerializeLastModified() { return LastModified.HasValue; }

            [XmlElement("priority")]
            public double? Priority { get; set; }
            public bool ShouldSerializePriority() { return Priority.HasValue; }
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {

            Sitemap sitemap = new Sitemap();

            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/home",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/faq",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/Login",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/cart",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/Signup",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/reviews",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/Content/Aboutus",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/Content/OurStores",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/careers",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/customizedcakes",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/corporateorders",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/content/CustomerServices",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/content/Testimonials",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/content/Shipping",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/content/ReturnPolicy",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/content/PrivacyPolicy",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/content/TermsandCondition",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/content/Contactus",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });
            sitemap.Add(new Location()
            {
                Url = "https://www.countryoven.com/franchise",
                ChangeFrequency = Location.eChangeFrequency.daily,
                Priority = 0.8D
            });




            DataSet response = AdminDL.Ins.GetSitemap();
            foreach (DataTable table in response.Tables)
            {

                foreach (DataRow dr in table.Rows)
                {
                    sitemap.Add(new Location()
                    {
                        Url = dr[0].ToString(),
                        ChangeFrequency = Location.eChangeFrequency.daily,
                        Priority = 0.8D
                    });
                }
            }

            //sitemap.Add(new Location()
            //{
            //    Url = "http://blog.mikecouturier.com/2011/07/create-zoomable-images-using-google.html"
            //});

            //sitemap.Add(new Location()
            //{
            //    Url = "http://blog.mikecouturier.com/p/sitemap.html",
            //    ChangeFrequency = Location.eChangeFrequency.daily,
            //    Priority = 0.8D
            //});

            //// one more random example
            //for (int i = 0; i < 3; i++)
            //    sitemap.Add(new Location()
            //    {
            //        Url = "http://blog.mikecouturier.com/dynamic-url/" + i
            //    });

            // In MVC you would just return an XmlReturn, in WebForms
            // you can do this...
            Response.Clear();
            XmlSerializer xs = new XmlSerializer(typeof(Sitemap));
            Response.ContentType = "text/xml";
            xs.Serialize(Response.Output, sitemap);
            Response.End();
        }
    }
}