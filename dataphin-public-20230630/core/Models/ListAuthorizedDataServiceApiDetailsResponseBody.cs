// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListAuthorizedDataServiceApiDetailsResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code. OK indicates that the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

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
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid parameter</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The query result.</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public ListAuthorizedDataServiceApiDetailsResponseBodyResult Result { get; set; }
        public class ListAuthorizedDataServiceApiDetailsResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The list of authorized API details.</para>
            /// </summary>
            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<ListAuthorizedDataServiceApiDetailsResponseBodyResultData> Data { get; set; }
            public class ListAuthorizedDataServiceApiDetailsResponseBodyResultData : TeaModel {
                /// <summary>
                /// <para>API_ID</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345</para>
                /// </summary>
                [NameInMap("ApiId")]
                [Validation(Required=false)]
                public long? ApiId { get; set; }

                /// <summary>
                /// <para>The name of the API.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GetData</para>
                /// </summary>
                [NameInMap("ApiName")]
                [Validation(Required=false)]
                public string ApiName { get; set; }

                /// <summary>
                /// <para>The ID of the application.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345</para>
                /// </summary>
                [NameInMap("AppId")]
                [Validation(Required=false)]
                public long? AppId { get; set; }

                /// <summary>
                /// <para>The permission type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Usage permission</para>
                /// </summary>
                [NameInMap("AuthType")]
                [Validation(Required=false)]
                public string AuthType { get; set; }

                /// <summary>
                /// <para>The list of authorized fields for the API in the development environment.</para>
                /// </summary>
                [NameInMap("AuthorizedDevReturnParameters")]
                [Validation(Required=false)]
                public List<ListAuthorizedDataServiceApiDetailsResponseBodyResultDataAuthorizedDevReturnParameters> AuthorizedDevReturnParameters { get; set; }
                public class ListAuthorizedDataServiceApiDetailsResponseBodyResultDataAuthorizedDevReturnParameters : TeaModel {
                    /// <summary>
                    /// <para>The example value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example1</para>
                    /// </summary>
                    [NameInMap("ExampleValue")]
                    [Validation(Required=false)]
                    public string ExampleValue { get; set; }

                    /// <summary>
                    /// <para>The authorization status of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("IsAuthorized")]
                    [Validation(Required=false)]
                    public int? IsAuthorized { get; set; }

                    /// <summary>
                    /// <para>The data type of the parameter. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>3: Long integer.</description></item>
                    /// <item><description>0: String.</description></item>
                    /// <item><description>4: Single-precision floating-point number.</description></item>
                    /// <item><description>11: Array.</description></item>
                    /// <item><description>8: Binary data.</description></item>
                    /// <item><description>2: Short integer.</description></item>
                    /// <item><description>10: Date and time in the yyyy-MM-dd HH:mm:ss format.</description></item>
                    /// <item><description>1: Integer.</description></item>
                    /// <item><description>12: Integer array.</description></item>
                    /// <item><description>9: High-precision decimal number.</description></item>
                    /// <item><description>6: Byte.</description></item>
                    /// <item><description>5: Double-precision floating-point number.</description></item>
                    /// <item><description>13: String array.</description></item>
                    /// <item><description>7: Boolean.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("ParameterDataType")]
                    [Validation(Required=false)]
                    public int? ParameterDataType { get; set; }

                    /// <summary>
                    /// <para>The description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>description1</para>
                    /// </summary>
                    [NameInMap("ParameterDescription")]
                    [Validation(Required=false)]
                    public string ParameterDescription { get; set; }

                    /// <summary>
                    /// <para>The name of the parameter.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>param1</para>
                    /// </summary>
                    [NameInMap("ParameterName")]
                    [Validation(Required=false)]
                    public string ParameterName { get; set; }

                }

                /// <summary>
                /// <para>The list of authorized fields for the API in the production environment.</para>
                /// </summary>
                [NameInMap("AuthorizedProdReturnParameters")]
                [Validation(Required=false)]
                public List<ListAuthorizedDataServiceApiDetailsResponseBodyResultDataAuthorizedProdReturnParameters> AuthorizedProdReturnParameters { get; set; }
                public class ListAuthorizedDataServiceApiDetailsResponseBodyResultDataAuthorizedProdReturnParameters : TeaModel {
                    /// <summary>
                    /// <para>The example value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example1</para>
                    /// </summary>
                    [NameInMap("ExampleValue")]
                    [Validation(Required=false)]
                    public string ExampleValue { get; set; }

                    /// <summary>
                    /// <para>The authorization status of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("IsAuthorized")]
                    [Validation(Required=false)]
                    public int? IsAuthorized { get; set; }

                    /// <summary>
                    /// <para>The data type of the parameter. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>3: Long integer.</description></item>
                    /// <item><description>0: String.</description></item>
                    /// <item><description>4: Single-precision floating-point number.</description></item>
                    /// <item><description>11: Array.</description></item>
                    /// <item><description>8: Binary data.</description></item>
                    /// <item><description>2: Short integer.</description></item>
                    /// <item><description>10: Date and time in the yyyy-MM-dd HH:mm:ss format.</description></item>
                    /// <item><description>1: Integer.</description></item>
                    /// <item><description>12: Integer array.</description></item>
                    /// <item><description>9: High-precision decimal number.</description></item>
                    /// <item><description>6: Byte.</description></item>
                    /// <item><description>5: Double-precision floating-point number.</description></item>
                    /// <item><description>13: String array.</description></item>
                    /// <item><description>7: Boolean.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("ParameterDataType")]
                    [Validation(Required=false)]
                    public int? ParameterDataType { get; set; }

                    /// <summary>
                    /// <para>The description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>description1</para>
                    /// </summary>
                    [NameInMap("ParameterDescription")]
                    [Validation(Required=false)]
                    public string ParameterDescription { get; set; }

                    /// <summary>
                    /// <para>The name of the parameter.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>param1</para>
                    /// </summary>
                    [NameInMap("ParameterName")]
                    [Validation(Required=false)]
                    public string ParameterName { get; set; }

                }

                /// <summary>
                /// <para>The description of the API.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Description1</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The validity period of API permissions in the development environment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2035-12-31</para>
                /// </summary>
                [NameInMap("DevAuthPeriod")]
                [Validation(Required=false)]
                public string DevAuthPeriod { get; set; }

                /// <summary>
                /// <para>The validity period of API permissions in the production environment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2035-12-31</para>
                /// </summary>
                [NameInMap("ProdAuthPeriod")]
                [Validation(Required=false)]
                public string ProdAuthPeriod { get; set; }

                /// <summary>
                /// <para>The ID of the data service project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10000</para>
                /// </summary>
                [NameInMap("ProjectId")]
                [Validation(Required=false)]
                public long? ProjectId { get; set; }

            }

            /// <summary>
            /// <para>The total count.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
