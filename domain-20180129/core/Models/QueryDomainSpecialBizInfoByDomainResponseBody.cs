// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class QueryDomainSpecialBizInfoByDomainResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether retries are allowed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>False</para>
        /// </summary>
        [NameInMap("AllowRetry")]
        [Validation(Required=false)]
        public bool? AllowRetry { get; set; }

        /// <summary>
        /// <para>The name of the application that generated the error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-com</para>
        /// </summary>
        [NameInMap("AppName")]
        [Validation(Required=false)]
        public string AppName { get; set; }

        /// <summary>
        /// <para>The dynamic error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PARAMETER.ILLEGALL</para>
        /// </summary>
        [NameInMap("DynamicCode")]
        [Validation(Required=false)]
        public string DynamicCode { get; set; }

        /// <summary>
        /// <para>The dynamic error message.</para>
        /// </summary>
        [NameInMap("DynamicMessage")]
        [Validation(Required=false)]
        public string DynamicMessage { get; set; }

        /// <summary>
        /// <para>The array of returned error parameters.</para>
        /// </summary>
        [NameInMap("ErrorArgs")]
        [Validation(Required=false)]
        public List<object> ErrorArgs { get; set; }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid parameter</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>110001</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The returned object.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public QueryDomainSpecialBizInfoByDomainResponseBodyModule Module { get; set; }
        public class QueryDomainSpecialBizInfoByDomainResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The audit message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Approved</para>
            /// </summary>
            [NameInMap("AuditMsg")]
            [Validation(Required=false)]
            public string AuditMsg { get; set; }

            /// <summary>
            /// <para>The business name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GOV.CN domain name registration (test003.cn)</para>
            /// </summary>
            [NameInMap("BizName")]
            [Validation(Required=false)]
            public string BizName { get; set; }

            /// <summary>
            /// <para>The business number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>A83E1D74-E46B-505C-947A-8C6B7E41C012</para>
            /// </summary>
            [NameInMap("BizNo")]
            [Validation(Required=false)]
            public string BizNo { get; set; }

            /// <summary>
            /// <para>The business status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>REGISTRANT_VSP_AUDIT_SUCCESS</para>
            /// </summary>
            [NameInMap("BizStatus")]
            [Validation(Required=false)]
            public string BizStatus { get; set; }

            /// <summary>
            /// <para>The service type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>govRegister</para>
            /// </summary>
            [NameInMap("BizType")]
            [Validation(Required=false)]
            public string BizType { get; set; }

            /// <summary>
            /// <para>The creation time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1673926270000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test003.cn</para>
            /// </summary>
            [NameInMap("DomainName")]
            [Validation(Required=false)]
            public string DomainName { get; set; }

            /// <summary>
            /// <para>The contact information.</para>
            /// </summary>
            [NameInMap("DomainSpecialBizContact")]
            [Validation(Required=false)]
            public QueryDomainSpecialBizInfoByDomainResponseBodyModuleDomainSpecialBizContact DomainSpecialBizContact { get; set; }
            public class QueryDomainSpecialBizInfoByDomainResponseBodyModuleDomainSpecialBizContact : TeaModel {
                /// <summary>
                /// <para>The business ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>258</para>
                /// </summary>
                [NameInMap("BizId")]
                [Validation(Required=false)]
                public long? BizId { get; set; }

                /// <summary>
                /// <para>The city.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Anshan</para>
                /// </summary>
                [NameInMap("CCity")]
                [Validation(Required=false)]
                public string CCity { get; set; }

                /// <summary>
                /// <para>The organization name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hebei Yidi Pipeline Manufacturing Co., Ltd</para>
                /// </summary>
                [NameInMap("CCompany")]
                [Validation(Required=false)]
                public string CCompany { get; set; }

                /// <summary>
                /// <para>The country code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CN</para>
                /// </summary>
                [NameInMap("CCountry")]
                [Validation(Required=false)]
                public string CCountry { get; set; }

                /// <summary>
                /// <para>The contact name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Tong Dawei</para>
                /// </summary>
                [NameInMap("CName")]
                [Validation(Required=false)]
                public string CName { get; set; }

                /// <summary>
                /// <para>The province.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Liaoning</para>
                /// </summary>
                [NameInMap("CProvince")]
                [Validation(Required=false)]
                public string CProvince { get; set; }

                /// <summary>
                /// <para>The address.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Room 4, Unit 1, Building 59, Xinkai Street, Tiexi District</para>
                /// </summary>
                [NameInMap("CVenu")]
                [Validation(Required=false)]
                public string CVenu { get; set; }

                /// <summary>
                /// <para>The city in English.</para>
                /// 
                /// <b>Example:</b>
                /// <para>an shan Shi</para>
                /// </summary>
                [NameInMap("ECity")]
                [Validation(Required=false)]
                public string ECity { get; set; }

                /// <summary>
                /// <para>The organization name in English.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hebeihuiheguandaozhizaoyouxiangongsi</para>
                /// </summary>
                [NameInMap("ECompany")]
                [Validation(Required=false)]
                public string ECompany { get; set; }

                /// <summary>
                /// <para>The contact name in English.</para>
                /// 
                /// <b>Example:</b>
                /// <para>tong da wei</para>
                /// </summary>
                [NameInMap("EName")]
                [Validation(Required=false)]
                public string EName { get; set; }

                /// <summary>
                /// <para>The province in English.</para>
                /// 
                /// <b>Example:</b>
                /// <para>liao ning</para>
                /// </summary>
                [NameInMap("EProvince")]
                [Validation(Required=false)]
                public string EProvince { get; set; }

                /// <summary>
                /// <para>The address in English.</para>
                /// 
                /// <b>Example:</b>
                /// <para>tie xi qu xin kai jie 59-4 hao</para>
                /// </summary>
                [NameInMap("EVenu")]
                [Validation(Required=false)]
                public string EVenu { get; set; }

                /// <summary>
                /// <para>The email address.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="mailto:username@example.com">username@example.com</a></para>
                /// </summary>
                [NameInMap("Email")]
                [Validation(Required=false)]
                public string Email { get; set; }

                /// <summary>
                /// <para>The extended information.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;bid&quot;:123456}</para>
                /// </summary>
                [NameInMap("Extend")]
                [Validation(Required=false)]
                public string Extend { get; set; }

                /// <summary>
                /// <para>The country code of the fax number.</para>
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
                /// <para>61284565</para>
                /// </summary>
                [NameInMap("FaxExt")]
                [Validation(Required=false)]
                public string FaxExt { get; set; }

                /// <summary>
                /// <para>The area code and fax or mobile phone number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>16604121234</para>
                /// </summary>
                [NameInMap("FaxMain")]
                [Validation(Required=false)]
                public string FaxMain { get; set; }

                /// <summary>
                /// <para>The mobile phone number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>156********</para>
                /// </summary>
                [NameInMap("Mobile")]
                [Validation(Required=false)]
                public string Mobile { get; set; }

                /// <summary>
                /// <para>The postal code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100000</para>
                /// </summary>
                [NameInMap("Postalcode")]
                [Validation(Required=false)]
                public string Postalcode { get; set; }

                /// <summary>
                /// <para>The type. Valid values: - 1: Individual. - 2: Enterprise.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("RegType")]
                [Validation(Required=false)]
                public int? RegType { get; set; }

                /// <summary>
                /// <para>The registrant ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>121000002****</para>
                /// </summary>
                [NameInMap("RegistrantId")]
                [Validation(Required=false)]
                public string RegistrantId { get; set; }

                /// <summary>
                /// <para>The country code of the phone number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>86</para>
                /// </summary>
                [NameInMap("TelArea")]
                [Validation(Required=false)]
                public string TelArea { get; set; }

                /// <summary>
                /// <para>The phone extension number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2756</para>
                /// </summary>
                [NameInMap("TelExt")]
                [Validation(Required=false)]
                public string TelExt { get; set; }

                /// <summary>
                /// <para>The area code and landline or mobile phone number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>16604121234</para>
                /// </summary>
                [NameInMap("TelMain")]
                [Validation(Required=false)]
                public string TelMain { get; set; }

                /// <summary>
                /// <para>The VSP contact ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>121000001****</para>
                /// </summary>
                [NameInMap("VspContactId")]
                [Validation(Required=false)]
                public string VspContactId { get; set; }

            }

            /// <summary>
            /// <para>The certificate information.</para>
            /// </summary>
            [NameInMap("DomainSpecialBizCredentials")]
            [Validation(Required=false)]
            public List<QueryDomainSpecialBizInfoByDomainResponseBodyModuleDomainSpecialBizCredentials> DomainSpecialBizCredentials { get; set; }
            public class QueryDomainSpecialBizInfoByDomainResponseBodyModuleDomainSpecialBizCredentials : TeaModel {
                /// <summary>
                /// <para>The associated flow ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123456</para>
                /// </summary>
                [NameInMap("BizId")]
                [Validation(Required=false)]
                public long? BizId { get; set; }

                /// <summary>
                /// <para>The certificate number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4111111111111110**</para>
                /// </summary>
                [NameInMap("CredentialNo")]
                [Validation(Required=false)]
                public string CredentialNo { get; set; }

                /// <summary>
                /// <para>The certificate type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SFZ</para>
                /// </summary>
                [NameInMap("CredentialType")]
                [Validation(Required=false)]
                public string CredentialType { get; set; }

                /// <summary>
                /// <para>The certificate URL.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://test.oss-cn-hangzhou.aliyuncs.com/20170522/1219541161213057_070445190.jpg">http://test.oss-cn-hangzhou.aliyuncs.com/20170522/1219541161213057_070445190.jpg</a></para>
                /// </summary>
                [NameInMap("CredentialUrl")]
                [Validation(Required=false)]
                public string CredentialUrl { get; set; }

                /// <summary>
                /// <para>The domain name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test003.cn</para>
                /// </summary>
                [NameInMap("DomainName")]
                [Validation(Required=false)]
                public string DomainName { get; set; }

                /// <summary>
                /// <para>Indicates whether the certificate belongs to the registrant.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("HolderCert")]
                [Validation(Required=false)]
                public int? HolderCert { get; set; }

                /// <summary>
                /// <para>The instance ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>S20172315BJ37809</para>
                /// </summary>
                [NameInMap("SaleId")]
                [Validation(Required=false)]
                public string SaleId { get; set; }

            }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-03-21 15:10:04.0</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The modification time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-03-21 15:10:04.0</para>
            /// </summary>
            [NameInMap("GmtModified")]
            [Validation(Required=false)]
            public string GmtModified { get; set; }

            /// <summary>
            /// <para>The primary key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>34083</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The order ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("OrderId")]
            [Validation(Required=false)]
            public string OrderId { get; set; }

            /// <summary>
            /// <para>The product ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ProductId")]
            [Validation(Required=false)]
            public string ProductId { get; set; }

            /// <summary>
            /// <para>The instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>S20172315BJ37809</para>
            /// </summary>
            [NameInMap("SaleId")]
            [Validation(Required=false)]
            public string SaleId { get; set; }

            /// <summary>
            /// <para>The business status for frontend use.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The business status description for frontend use.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Information review succeeded</para>
            /// </summary>
            [NameInMap("StatusDesc")]
            [Validation(Required=false)]
            public string StatusDesc { get; set; }

            /// <summary>
            /// <para>The update time. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1605607875000</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public long? UpdateTime { get; set; }

            /// <summary>
            /// <para>The user ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>121000000****</para>
            /// </summary>
            [NameInMap("UserId")]
            [Validation(Required=false)]
            public string UserId { get; set; }

        }

        /// <summary>
        /// <para>The unique request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>97663DFF-D24D-55AE-A577-6CC5AF20B732</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful. Valid values: - true: The call was successful. - false: The call failed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is processed synchronously.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Synchro")]
        [Validation(Required=false)]
        public bool? Synchro { get; set; }

    }

}
