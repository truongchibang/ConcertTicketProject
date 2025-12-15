using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace ConcertTicketProject.Services
{
    public class VnPayLibrary
    {
        private readonly SortedList<string, string> _requestData = new SortedList<string, string>(new VnPayCompare());
        private readonly SortedList<string, string> _responseData = new SortedList<string, string>(new VnPayCompare());

        public void AddRequestData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _requestData.Add(key, value);
            }
        }

        public void AddResponseData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _responseData.Add(key, value);
            }
        }

        public string GetResponseData(string key)
        {
            return _responseData.ContainsKey(key) ? _responseData[key] : string.Empty;
        }

        public string CreateRequestUrl(string baseUrl, string hashSecret)
        {
            // Build hashData (key=encoded(value)&...) và query (encoded(key)=encoded(value)&...)
            var hashDataSb = new StringBuilder();
            var queryDataSb = new StringBuilder();
            bool first = true;
            foreach (var kv in _requestData)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                {
                    var key = kv.Key.Trim();
                    var value = kv.Value.Trim();
                    var encodedValue = Uri.EscapeDataString(value).Replace("%20", "+"); // Encode value, space -> +
                    if (!first)
                    {
                        hashDataSb.Append('&');
                        queryDataSb.Append('&');
                    }
                    first = false;
                    // Hash: key=encodedValue (key raw)
                    hashDataSb.Append($"{key}={encodedValue}");
                    // Query: encodedKey=encodedValue
                    queryDataSb.Append($"{Uri.EscapeDataString(key)}={encodedValue}");
                }
            }
            string hashString = hashDataSb.ToString();
            string secureHash = HashAllFields(hashSecret, hashString); // HMAC-SHA512 lowercase
            // Append secureHash vào query
            queryDataSb.Append($"&vnp_SecureHash={secureHash}");
            return baseUrl + "?" + queryDataSb.ToString();
        }

        public bool ValidateSignature(string secureHash, string hashSecret)
        {
            // Build hashData từ response (re-encode value vì đã decoded)
            var hashDataSb = new StringBuilder();
            bool first = true;
            foreach (var kv in _responseData)
            {
                if (!string.IsNullOrEmpty(kv.Value) && kv.Key != "vnp_SecureHash" && kv.Key != "vnp_SecureHashType")
                {
                    var key = kv.Key.Trim();
                    var value = kv.Value.Trim();
                    var encodedValue = Uri.EscapeDataString(value).Replace("%20", "+"); // Re-encode value
                    if (!first) hashDataSb.Append('&');
                    first = false;
                    // Hash: key=encodedValue (key raw)
                    hashDataSb.Append($"{key}={encodedValue}");
                }
            }
            string hashString = hashDataSb.ToString();
            string myChecksum = HashAllFields(hashSecret, hashString);
            return myChecksum.Equals(secureHash, StringComparison.InvariantCultureIgnoreCase);
        }

        private string HashAllFields(string hashSecret, string fields)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(hashSecret);
            byte[] messageBytes = Encoding.UTF8.GetBytes(fields);
            using (var hmacsha512 = new HMACSHA512(keyBytes))
            {
                byte[] hashMessage = hmacsha512.ComputeHash(messageBytes);
                var sb = new StringBuilder();
                foreach (byte b in hashMessage)
                {
                    sb.Append(b.ToString("x2")); // Lowercase hex
                }
                return sb.ToString();
            }
        }
    }

    public class VnPayCompare : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            if (x == y) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return string.Compare(x, y, StringComparison.Ordinal);
        }
    }
}