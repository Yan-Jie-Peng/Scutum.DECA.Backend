using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Cryptography;
using System.Xml.Serialization;

namespace Scutum.Core
{
    public class LicenseHelper
    {
        /// <summary>
        /// ��Ȩ�ļ�
        /// </summary>
        public class LicenseFile
        {
            /// <summary>
            /// ��Ȩ���ݣ�Base64���룩
            /// </summary>
            public string LicenseContent { get; set; }

            /// <summary>
            /// ��ȨժҪ��Base64���룩
            /// </summary>
            public string LicenseSignature { get; set; }
        }

        /// <summary>
        /// ��Ȩ�ṹ
        /// </summary>
        [Serializable]
        public class LicenseStruct
        {
            public int LicenseId { get; set; }

            /// <summary>
            /// ��Ȩģʽ��On-Premise License������Ȩ��Subscription���϶��ģ�
            /// </summary>
            public int LicenseType { get; set; }

            public DateTime LicenseTimeStamp { get; set; }

            /// <summary>
            /// 0000000000Ĭ��Ϊ��������
            /// </summary>
            public int BrandOwnerId { get; set; }

            public string BrandOwnerName { get; set; }

            public int CustomerId { get; set; }

            public string CustomerName { get; set; }

            public int ProductId { get; set; }

            public string ProductName { get; set; }

            public int ProductEditionId { get; set; }

            public string ProductEditionName { get; set; }

            public string CpuId { get; set; }

            public string DockerId { get; set; }

            public int LimitedNumberOfClients { get; set; }

            public int LimitedNumberOfUsers { get; set; }

            public int LimitedNumberOfMachines { get; set; }

            public int LimitedNumberOfTags { get; set; }

            public int LimitedAnnualDataVolume { get; set; }

            public int LimitedNetworkBandwidth { get; set; }

            public DateTime IssueDate { get; set; }

            public DateTime ExpirationDate { get; set; }
        }

        public static LicenseStruct GetLicenseStruct(string liscenseFileName)
        {
            try
            {
                //���ļ���ȡLicenseFile
                LicenseFile licFile = new LicenseFile();
                using (FileStream fs = File.OpenRead(liscenseFileName))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(LicenseFile));
                    object obj = serializer.Deserialize(fs);
                    licFile = obj as LicenseFile;
                }

                //����Դ�ж�ȡ��Կ
                string sPublicKey = string.Empty;
                string sEmbFile = Assembly.GetExecutingAssembly().GetName().Name + ".PublicKey.xml";
                Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(sEmbFile);
                using (StreamReader sr = new StreamReader(stream))
                {
                    sPublicKey = sr.ReadToEnd();
                }
                DSACryptoServiceProvider dsa = new DSACryptoServiceProvider();
                dsa.FromXmlString(sPublicKey);
                byte[] licContent = Convert.FromBase64String(licFile.LicenseContent);
                byte[] licSignature = Convert.FromBase64String(licFile.LicenseSignature);

                // У��ǩ������ֹ���
                if (!dsa.VerifyData(licContent, licSignature))
                    throw new SecurityException("ǩ������Ȩ��ƥ�䡣");
                //��ȡ��Ȩ����
                var model = new LicenseStruct();
                var jsonStr = System.Text.Encoding.UTF8.GetString(licContent);
                try
                {
                    model = Newtonsoft.Json.JsonConvert.DeserializeObject<LicenseStruct>(jsonStr);
                }
                catch (Exception)
                {
                    throw new SecurityException("Invalid Type!");
                }

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static LicenseStruct GetLicenseStruct(Stream fs)
        {
            try
            {
                var model = new LicenseStruct();
                if (fs == null)
                {
                    return model;
                }

                XmlSerializer serializer = new XmlSerializer(typeof(LicenseFile));
                object obj = serializer.Deserialize(fs);
                LicenseFile licFile = obj as LicenseFile;

                //����Դ�ж�ȡ��Կ
                string sPublicKey = string.Empty;
                string sEmbFile = Assembly.GetExecutingAssembly().GetName().Name + ".PublicKey.xml";
                Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(sEmbFile);
                using (StreamReader sr = new StreamReader(stream))
                {
                    sPublicKey = sr.ReadToEnd();
                }
                DSACryptoServiceProvider dsa = new DSACryptoServiceProvider();
                dsa.FromXmlString(sPublicKey);
                byte[] licContent = Convert.FromBase64String(licFile.LicenseContent);
                byte[] licSignature = Convert.FromBase64String(licFile.LicenseSignature);

                // У��ǩ������ֹ���
                if (!dsa.VerifyData(licContent, licSignature))
                    throw new SecurityException("ǩ������Ȩ��ƥ�䡣");

                //��ȡ��Ȩ����
                var jsonStr = System.Text.Encoding.UTF8.GetString(licContent);
                try
                {
                    model = Newtonsoft.Json.JsonConvert.DeserializeObject<LicenseStruct>(jsonStr);
                }
                catch (Exception)
                {
                    throw new SecurityException("Invalid Type!");
                }
                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
