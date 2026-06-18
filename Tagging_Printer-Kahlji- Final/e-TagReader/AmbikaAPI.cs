//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Net;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;

//namespace _2CQR
//{
//    public class AmbikaAPI
//    {

//        public class ApiAuthResponse
//        {
//            public bool status { get; set; }
//            public string ledgerKey { get; set; }
//            public string message { get; set; }
//        }

//        public class DecimalStringConverter : JsonConverter
//        {
//            public override bool CanConvert(Type objectType)
//            {
//                return objectType == typeof(string);
//            }

//            public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
//            {
//                if (reader.TokenType == JsonToken.Float || reader.TokenType == JsonToken.Integer)
//                {
//                    string rawText = reader.Value?.ToString();

//                    if (reader is JsonTextReader textReader && textReader.Value != null)
//                        rawText = textReader.Value.ToString();

//                    return rawText;
//                }

//                return reader.Value?.ToString();
//            }

//            public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
//            {
//                writer.WriteValue(value);
//            }
//        }

//        public class OrnamentItem
//    {
//        [JsonProperty("GrossWeight")]
//        public decimal GrossWeight { get; set; }

//        [JsonProperty("ColorStoneGrossWeight")]
//        public decimal ColorStoneGrossWeight { get; set; }

//        [JsonProperty("PreciousStoneGrossWeight")]
//        public decimal PreciousStoneGrossWeight { get; set; }

//        [JsonProperty("DiamondGrossWeight")]
//        public decimal DiamondGrossWeight { get; set; }

//        [JsonProperty("Barcode")]
//        public string Barcode { get; set; }

//        [JsonProperty("NetWeight")]
//        public decimal NetWeight { get; set; }

//        [JsonProperty("RetailServiceRate")]
//        public decimal RetailServiceRate { get; set; }

//        [JsonProperty("DesignStyleName")]
//        public string DesignStyleName { get; set; }

//        [JsonProperty("StockItemName")]
//        public string StockItemName { get; set; }

//        [JsonProperty("StockItemCode")]
//        public string StockItemCode { get; set; }

//        [JsonProperty("StockItemPurity")]
//        public decimal StockItemPurity { get; set; }

//        [JsonProperty("DiamondAmount")]
//        public decimal DiamondAmount { get; set; }

//        [JsonProperty("DesignType")]
//        public string DesignType { get; set; }

//        [JsonProperty("Huid")]
//        public string Huid { get; set; }

//        [JsonProperty("Mrp")]
//        public decimal Mrp { get; set; }

//        [JsonProperty("Size")]
//        public string Size { get; set; }
//    }

//        public object AuthenticateUser()
//        {
//            try
//            {
//                if (!File.Exists(DC.API))
//                {
//                    DC.ErrorLogFile(DC.ERRFILELOC, "API file not found.");
//                    return null;
//                }

//                string[] api = File.ReadAllLines(DC.API);
//                if (api.Length < 4)
//                {
//                    DC.ErrorLogFile(DC.ERRFILELOC, "Invalid API config file.");
//                    return null;
//                }

//                string baseUrl = api[0].TrimEnd('/');
//                string username = api[1];
//                string password = api[2];
//                string userkey = api[3];

//                string method = $"/api/Api/RfidInetagration/ValidateUser?userName={username}&password={password}";
//                string fullUrl = baseUrl + method;

//                DC.ErrorLogFile(DC.ERRFILELOC, "Calling Auth API: " + fullUrl);

//                ServicePointManager.Expect100Continue = true;
//                ServicePointManager.SecurityProtocol =
//                    SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

//                HttpWebRequest request = WebRequest.CreateHttp(fullUrl);
//                request.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;
//                request.Method = "GET";
//                request.Proxy = null;

//                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
//                {
//                    if (response.StatusCode == HttpStatusCode.OK)
//                    {
//                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
//                        {
//                            string json = reader.ReadToEnd();
//                            DC.ErrorLogFile(DC.ERRFILELOC, "Auth API Response: " + json);

//                            var authResponse = JsonConvert.DeserializeObject<ApiAuthResponse>(json);

//                            if (authResponse != null && authResponse.status)
//                            {
//                                DC.ErrorLogFile(DC.ERRFILELOC, $"Authentication success. LedgerKey: {authResponse.ledgerKey}");
//                                DC.LedgerKey = authResponse.ledgerKey;

//                                // Fetch ornaments after successful auth
//                                var ornaments = GetAllEachOrnament(baseUrl, userkey, authResponse.ledgerKey);
//                                return ornaments;
//                            }
//                            else
//                            {
//                                DC.ErrorLogFile(DC.ERRFILELOC, "Authentication failed: " + authResponse?.message);
//                            }

//                            return authResponse;
//                        }
//                    }
//                    else
//                    {
//                        DC.ErrorLogFile(DC.ERRFILELOC, "Auth API failed with status: " + response.StatusCode);
//                        return null;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                DC.ErrorLogFile(DC.ERRFILELOC, "AuthenticateUser Exception: " + ex.ToString());
//                return null;
//            }
//        }

//        // --- Fetch ornament details ---
//        public List<OrnamentItem> GetAllEachOrnament(string baseUrl, string userKey, string ledgerKey, int page = 1)
//        {
//            try
//            {
//                string toDate = DateTime.Now.ToString("yyyy/MM/dd");
//                string method =
//                    $"/api/API/RfidInetagration/GetAllEachOrnament?userkey={userKey}&ledgerkey={ledgerKey}&toDate={Uri.EscapeDataString(toDate)}&page={page}";
//                string fullUrl = baseUrl.TrimEnd('/') + method;

//                DC.ErrorLogFile(DC.ERRFILELOC, "Calling GetAllEachOrnament API: " + fullUrl);

//                HttpWebRequest request = WebRequest.CreateHttp(fullUrl);
//                request.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;
//                request.Method = "GET";
//                request.Proxy = null;

//                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
//                {
//                    if (response.StatusCode == HttpStatusCode.OK)
//                    {
//                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
//                        {
//                            string json = reader.ReadToEnd();
//                            DC.ErrorLogFile(DC.ERRFILELOC, "Ornament API Response: " + json);

//                            JToken token = JToken.Parse(json);
//                            JArray itemsArray = token["Collection"] as JArray;

//                            var settings = new JsonSerializerSettings();
//                            settings.Converters.Add(new DecimalStringConverter());
//                            List<OrnamentItem> ornaments = itemsArray?.ToObject<List<OrnamentItem>>(JsonSerializer.Create(settings));

//                            if (ornaments != null && ornaments.Count > 0)
//                            {
//                                foreach (var o in ornaments)
//                                {
//                                    //DC.ErrorLogFile(DC.ERRFILELOC, $"Item: {o.StockItemName}, Code: {o.StockItemCode}, Barcode: {o.Barcode}, GrossWt: {o.GrossWeight}, NetWt: {o.NetWeight}, " +
//                                    //                                 $"ColorStoneGrossWt: {o.ColorStoneGrossWeight}, PreciousStoneGrossWt: {o.PreciousStoneGrossWeight}, DiamondGrossWt: {o.DiamondGrossWeight}, " + 
//                                    //                                 $"Purity: {o.StockItemPurity}, DiamondAmt: {o.DiamondAmount}, RetailRate: {o.RetailServiceRate}, DesignStyle: {o.DesignStyleName}, " +
//                                    //                                 $"DesignType: {o.DesignType}, HUID: {o.Huid}, MRP: {o.Mrp}, Size: {o.Size}");
//                                }
//                            }
//                            else
//                            {
//                                DC.ErrorLogFile(DC.ERRFILELOC, "No ornament data returned.");
//                            }

//                            return ornaments;
//                        }
//                    }
//                    else
//                    {
//                        DC.ErrorLogFile(DC.ERRFILELOC, "Ornament API failed with status: " + response.StatusCode);
//                        return null;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                DC.ErrorLogFile(DC.ERRFILELOC, "GetAllEachOrnament Exception: " + ex.ToString());
//                return null;
//            }
//        }


//    }
//}

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace _2CQR
{
    public class AmbikaAPI
    {
        public class ApiAuthResponse
        {
            public bool status { get; set; }
            public string ledgerKey { get; set; }
            public string message { get; set; }
        }

        public class DecimalStringConverter : JsonConverter
        {
            public override bool CanConvert(Type objectType) => objectType == typeof(string);

            public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
            {
                if (reader.TokenType == JsonToken.Float || reader.TokenType == JsonToken.Integer)
                    return reader.Value?.ToString();

                return reader.Value?.ToString();
            }

            public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
            {
                writer.WriteValue(value);
            }
        }

        public class OrnamentItem
        {
            [JsonProperty("GrossWeight")] public decimal GrossWeight { get; set; }
            [JsonProperty("ColorStoneGrossWeight")] public decimal ColorStoneGrossWeight { get; set; }
            [JsonProperty("PreciousStoneGrossWeight")] public decimal PreciousStoneGrossWeight { get; set; }
            [JsonProperty("DiamondGrossWeight")] public decimal DiamondGrossWeight { get; set; }
            [JsonProperty("Barcode")] public string Barcode { get; set; }
            [JsonProperty("NetWeight")] public decimal NetWeight { get; set; }
            [JsonProperty("RetailServiceRate")] public decimal RetailServiceRate { get; set; }
            [JsonProperty("DesignStyleName")] public string DesignStyleName { get; set; }
            [JsonProperty("StockItemName")] public string StockItemName { get; set; }
            [JsonProperty("StockItemCode")] public string StockItemCode { get; set; }
            [JsonProperty("StockItemPurity")] public decimal StockItemPurity { get; set; }
            [JsonProperty("DiamondAmount")] public decimal DiamondAmount { get; set; }
            [JsonProperty("DesignType")] public string DesignType { get; set; }
            [JsonProperty("SkuNumber")] public string SkuNumber { get; set; }
            [JsonProperty("Huid")] public string Huid { get; set; }
            [JsonProperty("Mrp")] public decimal Mrp { get; set; }
            [JsonProperty("Size")] public string Size { get; set; }
            [JsonProperty("BaseQty")] public decimal BaseQty { get; set; }
        }

        public object AuthenticateUser(Action<string, int, int> progressCallback = null)
        {
            try
            {
                if (!File.Exists(DC.API))
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "API file not found.");
                    return null;
                }

                string[] api = File.ReadAllLines(DC.API);
                if (api.Length < 4)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "Invalid API config file.");
                    return null;
                }

                string baseUrl = api[0].TrimEnd('/');
                string username = api[1];
                string password = api[2];
                string userkey = api[3];

                string method = $"/api/Api/RfidInetagration/ValidateUser?userName={username}&password={password}";
                string fullUrl = baseUrl + method;

                DC.ErrorLogFile(DC.ERRFILELOC, "Calling Auth API: " + fullUrl);

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                HttpWebRequest request = WebRequest.CreateHttp(fullUrl);
                request.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;
                request.Method = "GET";
                request.Proxy = null;

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                        {
                            string json = reader.ReadToEnd();
                            var authResponse = JsonConvert.DeserializeObject<ApiAuthResponse>(json);

                            if (authResponse != null && authResponse.status)
                            {
                                DC.ErrorLogFile(DC.ERRFILELOC, $"Authentication success. LedgerKey: {authResponse.ledgerKey}");
                                DC.LedgerKey = authResponse.ledgerKey;
                                //DC.BaseUrl = baseUrl;
                                //DC.UserKey = userkey;

                                // Fetch ornaments after successful auth
                                var ornaments = GetAllEachOrnament(baseUrl, userkey, authResponse.ledgerKey, progressCallback);
                                return ornaments;
                            }
                            else
                            {
                                DC.ErrorLogFile(DC.ERRFILELOC, "Authentication failed: " + authResponse?.message);
                                return null;
                            }
                        }
                    }
                    else
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "Auth API failed with status: " + response.StatusCode);
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "AuthenticateUser Exception: " + ex);
                return null;
            }
        }

        // --- Fetch ornament details with progress ---

        public List<OrnamentItem> GetAllEachOrnament(
    string baseUrl,
    string userKey,
    string ledgerKey,
    Action<string, int, int> progressCallback = null)
        {
            var allOrnaments = new List<OrnamentItem>();

            try
            {
                string toDate = DateTime.Now.ToString("yyyy/MM/dd");
                int currentPage = 1;
                int totalPages = 1;
                const int BATCH_SIZE = 50;

                progressCallback?.Invoke("Starting ornament data fetch...", 0, 1);

                do
                {
                    var batchOrnaments = new List<OrnamentItem>();

                    for (int i = 0; i < BATCH_SIZE && currentPage <= totalPages; i++, currentPage++)
                    {
                        string fullUrl = baseUrl.TrimEnd('/') + "/api/Api/RfidInetagration/GetAllEachOrnament";
                        string requestBody = JsonConvert.SerializeObject(new
                        {
                            toDate,
                            page = currentPage
                        });

                        byte[] bodyBytes = Encoding.UTF8.GetBytes(requestBody);

                        try
                        {
                            HttpWebRequest request = WebRequest.CreateHttp(fullUrl);
                            request.ServerCertificateValidationCallback = (sender, cert, chain, err) => true;
                            request.Method = "POST";
                            request.ContentType = "application/json";
                            request.Headers.Add("userkey", userKey);
                            request.Headers.Add("ledgerkey", ledgerKey);
                            request.ContentLength = bodyBytes.Length;
                            request.Proxy = null;
                            request.Timeout = 30000;
                            request.ReadWriteTimeout = 30000;

                            using (Stream requestStream = request.GetRequestStream())
                            {
                                requestStream.Write(bodyBytes, 0, bodyBytes.Length);
                            }

                            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                            {
                                if (response.StatusCode == HttpStatusCode.OK)
                                {
                                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                                    {
                                        string json = reader.ReadToEnd();

                                        JToken token = JToken.Parse(json);

                                        totalPages = token["TotalPages"]?.Value<int>() ?? 1;

                                        JArray itemsArray = token["Collection"] as JArray;

                                        var settings = new JsonSerializerSettings();
                                        settings.Converters.Add(new DecimalStringConverter());

                                        var ornaments = itemsArray?.ToObject<List<OrnamentItem>>(
                                            JsonSerializer.Create(settings));

                                        if (ornaments != null && ornaments.Count > 0)
                                        {
                                            batchOrnaments.AddRange(ornaments);

                                            progressCallback?.Invoke(
                                                $"📦 Page {currentPage}/{totalPages}: {ornaments.Count} items (Total so far: {allOrnaments.Count + batchOrnaments.Count})",
                                                currentPage,
                                                totalPages);
                                        }
                                    }
                                }
                                else
                                {
                                    string errorMsg =
                                        $"GetAllEachOrnament - Page:{currentPage}, Status:{response.StatusCode}, Url:{fullUrl}";

                                    DC.ErrorLogFile(DC.ERRFILELOC, errorMsg);

                                    progressCallback?.Invoke(
                                        $"⚠️ Page {currentPage} failed. Status: {response.StatusCode}",
                                        currentPage,
                                        totalPages);

                                    break;
                                }
                            }
                        }
                        catch (WebException webEx)
                        {
                            string responseText = "";

                            try
                            {
                                if (webEx.Response != null)
                                {
                                    using (var reader = new StreamReader(webEx.Response.GetResponseStream()))
                                    {
                                        responseText = reader.ReadToEnd();
                                    }
                                }
                            }
                            catch
                            {
                            }

                            DC.ErrorLogFile(
                                DC.ERRFILELOC,
                                $"GetAllEachOrnament WebException | Page:{currentPage} | Url:{fullUrl} | Error:{webEx} | Response:{responseText}");

                            progressCallback?.Invoke(
                                $"❌ Web Error on page {currentPage}: {webEx.Message}",
                                currentPage,
                                totalPages);
                        }
                        catch (Exception ex)
                        {
                            DC.ErrorLogFile(
                                DC.ERRFILELOC,
                                $"GetAllEachOrnament Exception | Page:{currentPage} | Url:{fullUrl} | Error:{ex}");

                            progressCallback?.Invoke(
                                $"❌ Error on page {currentPage}: {ex.Message}",
                                currentPage,
                                totalPages);
                        }

                        Thread.Sleep(80);
                    }

                    if (batchOrnaments.Count > 0)
                    {
                        allOrnaments.AddRange(batchOrnaments);
                        batchOrnaments.Clear();

                        GC.Collect();
                    }

                } while (currentPage <= totalPages);

                progressCallback?.Invoke(
                    $"✅ Completed. Total {allOrnaments.Count} items fetched.",
                    totalPages,
                    totalPages);

                return allOrnaments;
            }
            catch (Exception ex)
            {
                DC.ErrorLogFile(
                    DC.ERRFILELOC,
                    "GetAllEachOrnament Exception: " + ex);

                progressCallback?.Invoke(
                    $"❌ GetAllEachOrnament Exception: {ex.Message}",
                    0,
                    1);

                return allOrnaments;
            }
        }
        //public List<OrnamentItem> GetAllEachOrnament(
        //    string baseUrl, string userKey, string ledgerKey,
        //    Action<string, int, int> progressCallback = null)
        //{
        //    var allOrnaments = new List<OrnamentItem>();
        //    try
        //    {
        //        string toDate = DateTime.Now.ToString("yyyy/MM/dd");
        //        int currentPage = 1;
        //        int totalPages = 1;
        //        const int BATCH_SIZE = 50;

        //        progressCallback?.Invoke("Starting ornament data fetch...", 0, 1);

        //        do
        //        {
        //            var batchOrnaments = new List<OrnamentItem>();

        //            for (int i = 0; i < BATCH_SIZE && currentPage <= totalPages; i++, currentPage++)
        //            {
        //                string fullUrl = baseUrl.TrimEnd('/') + "/api/Api/RfidInetagration/GetAllEachOrnament";
        //                string requestBody = JsonConvert.SerializeObject(new { toDate, page = currentPage });
        //                byte[] bodyBytes = Encoding.UTF8.GetBytes(requestBody);

        //                try
        //                {
        //                    HttpWebRequest request = WebRequest.CreateHttp(fullUrl);
        //                    request.ServerCertificateValidationCallback = (sender, cert, chain, err) => true;
        //                    request.Method = "POST";
        //                    request.ContentType = "application/json";
        //                    request.Headers.Add("userkey", userKey);
        //                    request.Headers.Add("ledgerkey", ledgerKey);
        //                    request.ContentLength = bodyBytes.Length;
        //                    request.Proxy = null;

        //                    using (Stream requestStream = request.GetRequestStream())
        //                    {
        //                        requestStream.Write(bodyBytes, 0, bodyBytes.Length);
        //                    }

        //                    using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
        //                    {
        //                        if (response.StatusCode == HttpStatusCode.OK)
        //                        {
        //                            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
        //                            {
        //                                string json = reader.ReadToEnd();

        //                                JToken token = JToken.Parse(json);
        //                                totalPages = token["TotalPages"]?.Value<int>() ?? 1;
        //                                JArray itemsArray = token["Collection"] as JArray;

        //                                var settings = new JsonSerializerSettings();
        //                                settings.Converters.Add(new DecimalStringConverter());

        //                                var ornaments = itemsArray?.ToObject<List<OrnamentItem>>(JsonSerializer.Create(settings));
        //                                if (ornaments != null && ornaments.Count > 0)
        //                                {
        //                                    batchOrnaments.AddRange(ornaments);
        //                                    progressCallback?.Invoke(
        //                                        $"📦 Page {currentPage}/{totalPages}: {ornaments.Count} items (Total so far: {allOrnaments.Count + batchOrnaments.Count})",
        //                                        currentPage, totalPages);
        //                                }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            progressCallback?.Invoke($"⚠️ Page {currentPage} failed. Status: {response.StatusCode}", currentPage, totalPages);
        //                            break;
        //                        }
        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    progressCallback?.Invoke($"❌ Error on page {currentPage}: {ex.Message}", currentPage, totalPages);
        //                }

        //                Thread.Sleep(80);
        //            }

        //            if (batchOrnaments.Count > 0)
        //            {
        //                allOrnaments.AddRange(batchOrnaments);
        //                batchOrnaments.Clear();
        //                GC.Collect();
        //            }

        //        } while (currentPage <= totalPages);

        //        progressCallback?.Invoke($"✅ Completed. Total {allOrnaments.Count} items fetched.", totalPages, totalPages);
        //        return allOrnaments;
        //    }
        //    catch (Exception ex)
        //    {
        //        progressCallback?.Invoke($"❌ GetAllEachOrnament Exception: {ex.Message}", 0, 1);
        //        return allOrnaments;
        //    }
        //}
    }
}

