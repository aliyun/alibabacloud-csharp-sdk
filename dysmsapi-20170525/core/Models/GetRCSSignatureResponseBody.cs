// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class GetRCSSignatureResponseBody : TeaModel {
        /// <summary>
        /// <para>The details returned when access is denied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The request status code. OK indicates that the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetRCSSignatureResponseBodyData Data { get; set; }
        public class GetRCSSignatureResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The industry type code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9</para>
            /// </summary>
            [NameInMap("Category")]
            [Validation(Required=false)]
            public long? Category { get; set; }

            /// <summary>
            /// <para>The unique identifier of the Chatbot.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RCS_CHATBOT_123410123</para>
            /// </summary>
            [NameInMap("ChatbotCode")]
            [Validation(Required=false)]
            public string ChatbotCode { get; set; }

            /// <summary>
            /// <para>The name of the Chatbot.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Chinese name example</para>
            /// </summary>
            [NameInMap("ChatbotName")]
            [Validation(Required=false)]
            public string ChatbotName { get; set; }

            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Aliyun official Chatbot</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The latitude of the address. The value is in numeric format with up to 3 decimal places.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30.000</para>
            /// </summary>
            [NameInMap("Latitude")]
            [Validation(Required=false)]
            public string Latitude { get; set; }

            /// <summary>
            /// <para>The fileKey of the logo image.</para>
            /// </summary>
            [NameInMap("Logo")]
            [Validation(Required=false)]
            public string Logo { get; set; }

            /// <summary>
            /// <para>The longitude of the address. The value is in numeric format with up to 3 decimal places.</para>
            /// 
            /// <b>Example:</b>
            /// <para>120.000</para>
            /// </summary>
            [NameInMap("Longitude")]
            [Validation(Required=false)]
            public string Longitude { get; set; }

            /// <summary>
            /// <para>The office address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>No.XX, XX Road, Xihu District, Hangzhou</para>
            /// </summary>
            [NameInMap("OfficeAddress")]
            [Validation(Required=false)]
            public string OfficeAddress { get; set; }

            /// <summary>
            /// <para>The list of registration results.</para>
            /// </summary>
            [NameInMap("RegisterResultList")]
            [Validation(Required=false)]
            public List<GetRCSSignatureResponseBodyDataRegisterResultList> RegisterResultList { get; set; }
            public class GetRCSSignatureResponseBodyDataRegisterResultList : TeaModel {
                /// <summary>
                /// <para>The carrier code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mobile</para>
                /// </summary>
                [NameInMap("OperatorCode")]
                [Validation(Required=false)]
                public string OperatorCode { get; set; }

                /// <summary>
                /// <para>The product type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ProductType")]
                [Validation(Required=false)]
                public long? ProductType { get; set; }

                /// <summary>
                /// <para>The time when the registration was completed, in the format of YYYY-MM-DD HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-04-01 00:00:00</para>
                /// </summary>
                [NameInMap("RegisterCompleteTime")]
                [Validation(Required=false)]
                public string RegisterCompleteTime { get; set; }

                /// <summary>
                /// <para>The registration status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>1</b>: Registration in progress.</description></item>
                /// <item><description><b>2</b>: Registration failed.</description></item>
                /// <item><description><b>3</b>: Registration succeeded.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("RegisterStatus")]
                [Validation(Required=false)]
                public long? RegisterStatus { get; set; }

                /// <summary>
                /// <para>The list of registration status reasons.</para>
                /// </summary>
                [NameInMap("RegisterStatusReasons")]
                [Validation(Required=false)]
                public List<GetRCSSignatureResponseBodyDataRegisterResultListRegisterStatusReasons> RegisterStatusReasons { get; set; }
                public class GetRCSSignatureResponseBodyDataRegisterResultListRegisterStatusReasons : TeaModel {
                    /// <summary>
                    /// <para>The reason code of the registration status.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1001</para>
                    /// </summary>
                    [NameInMap("ReasonCode")]
                    [Validation(Required=false)]
                    public string ReasonCode { get; set; }

                    /// <summary>
                    /// <para>The list of reason descriptions.</para>
                    /// </summary>
                    [NameInMap("ReasonDescList")]
                    [Validation(Required=false)]
                    public List<string> ReasonDescList { get; set; }

                }

            }

            /// <summary>
            /// <para>The service email address.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:service@example.com">service@example.com</a></para>
            /// </summary>
            [NameInMap("ServiceEmail")]
            [Validation(Required=false)]
            public string ServiceEmail { get; set; }

            /// <summary>
            /// <para>The service phone number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>400-800-****</para>
            /// </summary>
            [NameInMap("ServicePhone")]
            [Validation(Required=false)]
            public string ServicePhone { get; set; }

            /// <summary>
            /// <para>The URL of the terms of service.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://www.example.com/terms">https://www.example.com/terms</a></para>
            /// </summary>
            [NameInMap("ServiceTerms")]
            [Validation(Required=false)]
            public string ServiceTerms { get; set; }

            /// <summary>
            /// <para>The URL of the official service website.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://www.example.com">https://www.example.com</a></para>
            /// </summary>
            [NameInMap("ServiceWebsite")]
            [Validation(Required=false)]
            public string ServiceWebsite { get; set; }

            /// <summary>
            /// <para>The list of listing results.</para>
            /// </summary>
            [NameInMap("ShelfResultList")]
            [Validation(Required=false)]
            public List<GetRCSSignatureResponseBodyDataShelfResultList> ShelfResultList { get; set; }
            public class GetRCSSignatureResponseBodyDataShelfResultList : TeaModel {
                /// <summary>
                /// <para>The carrier code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mobile</para>
                /// </summary>
                [NameInMap("OperatorCode")]
                [Validation(Required=false)]
                public string OperatorCode { get; set; }

                /// <summary>
                /// <para>The product type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ProductType")]
                [Validation(Required=false)]
                public long? ProductType { get; set; }

                /// <summary>
                /// <para>The listing status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>1</b>: Listing in progress.</description></item>
                /// <item><description><b>2</b>: Listing succeeded.</description></item>
                /// <item><description><b>3</b>: Listing failed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("ShelfStatus")]
                [Validation(Required=false)]
                public long? ShelfStatus { get; set; }

                /// <summary>
                /// <para>The list of listing status reasons.</para>
                /// </summary>
                [NameInMap("ShelfStatusReasons")]
                [Validation(Required=false)]
                public List<GetRCSSignatureResponseBodyDataShelfResultListShelfStatusReasons> ShelfStatusReasons { get; set; }
                public class GetRCSSignatureResponseBodyDataShelfResultListShelfStatusReasons : TeaModel {
                    /// <summary>
                    /// <para>The reason code of the listing status.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1001</para>
                    /// </summary>
                    [NameInMap("ReasonCode")]
                    [Validation(Required=false)]
                    public string ReasonCode { get; set; }

                    /// <summary>
                    /// <para>The list of reason descriptions.</para>
                    /// </summary>
                    [NameInMap("ReasonDescList")]
                    [Validation(Required=false)]
                    public List<string> ReasonDescList { get; set; }

                }

            }

            /// <summary>
            /// <para>The unique identifier of the signature.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100000</para>
            /// </summary>
            [NameInMap("SignId")]
            [Validation(Required=false)]
            public long? SignId { get; set; }

            /// <summary>
            /// <para>The signature name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Chinese name example</para>
            /// </summary>
            [NameInMap("SignName")]
            [Validation(Required=false)]
            public string SignName { get; set; }

        }

        /// <summary>
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A90E4451-FED7-49D2-87C8-00700A8C4D0D</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The call was successful.</description></item>
        /// <item><description><b>false</b>: The call failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
