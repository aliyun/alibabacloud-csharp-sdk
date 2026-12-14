// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class RealNameContactData : TeaModel {
        /// <summary>
        /// <para>The registrant and contact information, including names or organization names in Chinese and English, as well as telephone and fax numbers.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Contactor")]
        [Validation(Required=false)]
        public RealNameContactDataContactor Contactor { get; set; }
        public class RealNameContactDataContactor : TeaModel {
            /// <summary>
            /// <para>The address in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1 Example Road</para>
            /// </summary>
            [NameInMap("Address")]
            [Validation(Required=false)]
            public string Address { get; set; }

            /// <summary>
            /// <para>The city in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Hangzhou</para>
            /// </summary>
            [NameInMap("City")]
            [Validation(Required=false)]
            public string City { get; set; }

            /// <summary>
            /// <para>The pinyin of the registrant name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Shi Li Ke Ji You Xian Gong Si</para>
            /// </summary>
            [NameInMap("CompanyPinyin")]
            [Validation(Required=false)]
            public string CompanyPinyin { get; set; }

            /// <summary>
            /// <para>The abbreviation of the registrant name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SLKJ</para>
            /// </summary>
            [NameInMap("CompanySuoxie")]
            [Validation(Required=false)]
            public string CompanySuoxie { get; set; }

            /// <summary>
            /// <para>The organization type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>S18</para>
            /// </summary>
            [NameInMap("CompanyType")]
            [Validation(Required=false)]
            public string CompanyType { get; set; }

            /// <summary>
            /// <para>The country or region code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CN</para>
            /// </summary>
            [NameInMap("Country")]
            [Validation(Required=false)]
            public string Country { get; set; }

            /// <summary>
            /// <para>The email address of the new registrant.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:holder@example.com">holder@example.com</a></para>
            /// </summary>
            [NameInMap("Email")]
            [Validation(Required=false)]
            public string Email { get; set; }

            /// <summary>
            /// <para>The international area code of the fax number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>86</para>
            /// </summary>
            [NameInMap("FaxArea")]
            [Validation(Required=false)]
            public string FaxArea { get; set; }

            /// <summary>
            /// <para>The fax extension number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234</para>
            /// </summary>
            [NameInMap("FaxExt")]
            [Validation(Required=false)]
            public string FaxExt { get; set; }

            /// <summary>
            /// <para>The fax number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>00000000</para>
            /// </summary>
            [NameInMap("FaxNumber")]
            [Validation(Required=false)]
            public string FaxNumber { get; set; }

            /// <summary>
            /// <para>The regional area code of the fax number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>571</para>
            /// </summary>
            [NameInMap("FaxZone")]
            [Validation(Required=false)]
            public string FaxZone { get; set; }

            /// <summary>
            /// <para>The first name of the contact in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Example</para>
            /// </summary>
            [NameInMap("FirstName")]
            [Validation(Required=false)]
            public string FirstName { get; set; }

            /// <summary>
            /// <para>The last name of the contact in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Li</para>
            /// </summary>
            [NameInMap("LastName")]
            [Validation(Required=false)]
            public string LastName { get; set; }

            /// <summary>
            /// <para>The person in charge.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample person in charge</para>
            /// </summary>
            [NameInMap("Leader")]
            [Validation(Required=false)]
            public string Leader { get; set; }

            /// <summary>
            /// <para>The mobile phone number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1380000****</para>
            /// </summary>
            [NameInMap("Mobile")]
            [Validation(Required=false)]
            public string Mobile { get; set; }

            /// <summary>
            /// <para>The postal code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>310000</para>
            /// </summary>
            [NameInMap("PostalCode")]
            [Validation(Required=false)]
            public string PostalCode { get; set; }

            /// <summary>
            /// <para>The province in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhejiang</para>
            /// </summary>
            [NameInMap("Province")]
            [Validation(Required=false)]
            public string Province { get; set; }

            /// <summary>
            /// <para>The purpose of the domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Corporate website</para>
            /// </summary>
            [NameInMap("Purpose")]
            [Validation(Required=false)]
            public string Purpose { get; set; }

            /// <summary>
            /// <para>The name of the registrant in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Example Technology Co., Ltd.</para>
            /// </summary>
            [NameInMap("RegistrantOrganization")]
            [Validation(Required=false)]
            public string RegistrantOrganization { get; set; }

            /// <summary>
            /// <para>The registrant type. Valid values: 1: Individual. 2: Enterprise.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("RegistrantType")]
            [Validation(Required=false)]
            public string RegistrantType { get; set; }

            /// <summary>
            /// <para>The international area code of the telephone number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>86</para>
            /// </summary>
            [NameInMap("TelArea")]
            [Validation(Required=false)]
            public string TelArea { get; set; }

            /// <summary>
            /// <para>The telephone extension number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234</para>
            /// </summary>
            [NameInMap("TelExt")]
            [Validation(Required=false)]
            public string TelExt { get; set; }

            /// <summary>
            /// <para>The regional area code of the telephone number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>571</para>
            /// </summary>
            [NameInMap("TelZone")]
            [Validation(Required=false)]
            public string TelZone { get; set; }

            /// <summary>
            /// <para>The telephone number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>00000000</para>
            /// </summary>
            [NameInMap("Telephone")]
            [Validation(Required=false)]
            public string Telephone { get; set; }

            /// <summary>
            /// <para>The website address.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://www.example.com">https://www.example.com</a></para>
            /// </summary>
            [NameInMap("Url")]
            [Validation(Required=false)]
            public string Url { get; set; }

            /// <summary>
            /// <para>The address in Chinese.</para>
            /// 
            /// <b>Example:</b>
            /// <para>示例路 1 号</para>
            /// </summary>
            [NameInMap("ZhAddress")]
            [Validation(Required=false)]
            public string ZhAddress { get; set; }

            /// <summary>
            /// <para>The city in Chinese.</para>
            /// 
            /// <b>Example:</b>
            /// <para>杭州</para>
            /// </summary>
            [NameInMap("ZhCity")]
            [Validation(Required=false)]
            public string ZhCity { get; set; }

            /// <summary>
            /// <para>The province in Chinese.</para>
            /// 
            /// <b>Example:</b>
            /// <para>浙江</para>
            /// </summary>
            [NameInMap("ZhProvince")]
            [Validation(Required=false)]
            public string ZhProvince { get; set; }

            /// <summary>
            /// <para>The name of the contact in Chinese.</para>
            /// 
            /// <b>Example:</b>
            /// <para>示例联系人</para>
            /// </summary>
            [NameInMap("ZhRegistrantName")]
            [Validation(Required=false)]
            public string ZhRegistrantName { get; set; }

            /// <summary>
            /// <para>The name of the registrant in Chinese.</para>
            /// 
            /// <b>Example:</b>
            /// <para>示例科技有限公司</para>
            /// </summary>
            [NameInMap("ZhRegistrantOrganization")]
            [Validation(Required=false)]
            public string ZhRegistrantOrganization { get; set; }

        }

        /// <summary>
        /// <para>The unique non-empty alias for the information within the current request, which is referenced by ContactInfoKey in the domain name details.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>contact-1</para>
        /// </summary>
        [NameInMap("Key")]
        [Validation(Required=false)]
        public string Key { get; set; }

        /// <summary>
        /// <para>The additional information provided by full suffix and optional target product. This parameter is optional if not needed.</para>
        /// </summary>
        [NameInMap("ProductContacts")]
        [Validation(Required=false)]
        public List<RealNameContactDataProductContacts> ProductContacts { get; set; }
        public class RealNameContactDataProductContacts : TeaModel {
            /// <summary>
            /// <para>The extension fields for the suffix and applicable product, passed as a JSON object while retaining the value types and nested structure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;nexusCategory&quot;:&quot;C21&quot;,&quot;appPurpose&quot;:&quot;P2&quot;}</para>
            /// </summary>
            [NameInMap("Extensions")]
            [Validation(Required=false)]
            public Dictionary<string, object> Extensions { get; set; }

            /// <summary>
            /// <para>The optional target product ID. An empty value indicates general information for the suffix, and a non-empty value indicates product-specific information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("ProductId")]
            [Validation(Required=false)]
            public string ProductId { get; set; }

            /// <summary>
            /// <para>The full domain name suffix without a leading dot, such as com and com.cn.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>us</para>
            /// </summary>
            [NameInMap("Suffix")]
            [Validation(Required=false)]
            public string Suffix { get; set; }

        }

        /// <summary>
        /// <para>The existing set of real-name certificates for the contact.</para>
        /// </summary>
        [NameInMap("RealNameCredentials")]
        [Validation(Required=false)]
        public List<RealNameContactDataRealNameCredentials> RealNameCredentials { get; set; }
        public class RealNameContactDataRealNameCredentials : TeaModel {
            /// <summary>
            /// <para>The standard Base64 content of the original file bytes, encoded in a single line.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+aR2kAAAAASUVORK5CYII=</para>
            /// </summary>
            [NameInMap("CredentialsFileContent")]
            [Validation(Required=false)]
            public string CredentialsFileContent { get; set; }

            /// <summary>
            /// <para>The file name of the material, including the file name extension. This parameter is optional if the original material has no name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>business-license.png</para>
            /// </summary>
            [NameInMap("CredentialsFileName")]
            [Validation(Required=false)]
            public string CredentialsFileName { get; set; }

            /// <summary>
            /// <para>The certificate number. This parameter is optional for SQB and QT, but required for other types.</para>
            /// 
            /// <b>Example:</b>
            /// <para>91330000**********</para>
            /// </summary>
            [NameInMap("CredentialsNo")]
            [Validation(Required=false)]
            public string CredentialsNo { get; set; }

            /// <summary>
            /// <para>The code of the original certificate type, validated against the types supported by the common module.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>YYZZ</para>
            /// </summary>
            [NameInMap("CredentialsType")]
            [Validation(Required=false)]
            public string CredentialsType { get; set; }

            /// <summary>
            /// <para>The existing certificate purpose for the current material. For registration, you can pass SUBJECT, CONTACT, or SUPPLEMENT. This parameter is optional if missing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUBJECT</para>
            /// </summary>
            [NameInMap("RealNameRole")]
            [Validation(Required=false)]
            public string RealNameRole { get; set; }

        }

        /// <summary>
        /// <para>The existing real-name verification results of the contact. A single audit artifact comes from the same applicable successful result.</para>
        /// </summary>
        [NameInMap("RealNameEvidence")]
        [Validation(Required=false)]
        public RealNameContactDataRealNameEvidence RealNameEvidence { get; set; }
        public class RealNameContactDataRealNameEvidence : TeaModel {
            /// <summary>
            /// <para>The real-name verification results for each audit target, passed as a JSON array.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Results")]
            [Validation(Required=false)]
            public List<RealNameContactDataRealNameEvidenceResults> Results { get; set; }
            public class RealNameContactDataRealNameEvidenceResults : TeaModel {
                /// <summary>
                /// <para>The actual audit channel. Available successful results must include the channel.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn</para>
                /// </summary>
                [NameInMap("AuditInterface")]
                [Validation(Required=false)]
                public string AuditInterface { get; set; }

                /// <summary>
                /// <para>The failure category of the original audit result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RealNameVerificationFailed</para>
                /// </summary>
                [NameInMap("ErrorCode")]
                [Validation(Required=false)]
                public string ErrorCode { get; set; }

                /// <summary>
                /// <para>The security failure description of the original audit result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Real-name verification failed</para>
                /// </summary>
                [NameInMap("ErrorMessage")]
                [Validation(Required=false)]
                public string ErrorMessage { get; set; }

                /// <summary>
                /// <para>The IANA ID of the registrar, keeping the actual value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1599</para>
                /// </summary>
                [NameInMap("IanaId")]
                [Validation(Required=false)]
                public int? IanaId { get; set; }

                /// <summary>
                /// <para>The registry contact ID of the successful result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>EXAMPLE-REGISTRANT</para>
                /// </summary>
                [NameInMap("RegistrantId")]
                [Validation(Required=false)]
                public string RegistrantId { get; set; }

                /// <summary>
                /// <para>The initial audit status, which uses the Basic result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SUCCESS</para>
                /// </summary>
                [NameInMap("RegistrarAuditStatus")]
                [Validation(Required=false)]
                public string RegistrarAuditStatus { get; set; }

                /// <summary>
                /// <para>The registry to which the real-name verification result applies, such as cnnic and cnnic_intl.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cnnic</para>
                /// </summary>
                [NameInMap("Registry")]
                [Validation(Required=false)]
                public string Registry { get; set; }

                /// <summary>
                /// <para>The identifier of the actual audit result. This parameter is optional if the result is not generated or is missing historically.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123456789</para>
                /// </summary>
                [NameInMap("ResultId")]
                [Validation(Required=false)]
                public string ResultId { get; set; }

                /// <summary>
                /// <para>The real-name verification code of the successful result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>EXAMPLE-RNVC</para>
                /// </summary>
                [NameInMap("Rnvc")]
                [Validation(Required=false)]
                public string Rnvc { get; set; }

                /// <summary>
                /// <para>The actual audit stage of the audit target.</para>
                /// 
                /// <b>Example:</b>
                /// <para>COMPLETED</para>
                /// </summary>
                [NameInMap("Stage")]
                [Validation(Required=false)]
                public string Stage { get; set; }

                /// <summary>
                /// <para>The result status of the audit target, which uses the status values of Basic.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SUCCESS</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The vendor contact ID of the successful result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345678</para>
                /// </summary>
                [NameInMap("VspContactId")]
                [Validation(Required=false)]
                public string VspContactId { get; set; }

            }

            /// <summary>
            /// <para>The status of the entire set of real-name verification results, which uses the status values of Basic.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

    }

}
