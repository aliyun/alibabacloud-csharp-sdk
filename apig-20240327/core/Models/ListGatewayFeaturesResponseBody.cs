// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ListGatewayFeaturesResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListGatewayFeaturesResponseBodyData Data { get; set; }
        public class ListGatewayFeaturesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of parameter settings.</para>
            /// </summary>
            [NameInMap("items")]
            [Validation(Required=false)]
            public List<ListGatewayFeaturesResponseBodyDataItems> Items { get; set; }
            public class ListGatewayFeaturesResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>The runtime constraints calculated based on the current gateway form. This field is returned only for specific features.</para>
                /// </summary>
                [NameInMap("constraints")]
                [Validation(Required=false)]
                public ListGatewayFeaturesResponseBodyDataItemsConstraints Constraints { get; set; }
                public class ListGatewayFeaturesResponseBodyDataItemsConstraints : TeaModel {
                    /// <summary>
                    /// <para>The maximum collection size limit for a single body in bytes. This field is returned based on the managed mode of the gateway deployment cluster and is returned only for log-request-response.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>5120</para>
                    /// </summary>
                    [NameInMap("bodyMaxSizeLimit")]
                    [Validation(Required=false)]
                    public int? BodyMaxSizeLimit { get; set; }

                }

                /// <summary>
                /// <para>The parameter definition.</para>
                /// </summary>
                [NameInMap("definition")]
                [Validation(Required=false)]
                public ListGatewayFeaturesResponseBodyDataItemsDefinition Definition { get; set; }
                public class ListGatewayFeaturesResponseBodyDataItemsDefinition : TeaModel {
                    /// <summary>
                    /// <para>The default value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>&quot;true&quot;</para>
                    /// </summary>
                    [NameInMap("defaultValue")]
                    [Validation(Required=false)]
                    public string DefaultValue { get; set; }

                    /// <summary>
                    /// <para>The parameter description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Applies to the request and response phases. Enabling gzip compresses requests and responses, which reduces gateway traffic but increases gateway CPU consumption</para>
                    /// </summary>
                    [NameInMap("description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The display name of the parameter.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>EnableGzip</para>
                    /// </summary>
                    [NameInMap("displayName")]
                    [Validation(Required=false)]
                    public string DisplayName { get; set; }

                    /// <summary>
                    /// <para>The parameter group. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>Telemetry: Observability parameters.</description></item>
                    /// <item><description>Engine: Engine parameters.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Engine</para>
                    /// </summary>
                    [NameInMap("group")]
                    [Validation(Required=false)]
                    public string Group { get; set; }

                    /// <summary>
                    /// <para>The input type of the parameter. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>Trigger: Switch.</description></item>
                    /// <item><description>Input: Input field.</description></item>
                    /// <item><description>SingleSelect: Single selection.</description></item>
                    /// <item><description>MultiSelect: Multiple selection.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Trigger</para>
                    /// </summary>
                    [NameInMap("inputType")]
                    [Validation(Required=false)]
                    public string InputType { get; set; }

                    /// <summary>
                    /// <para>The maximum length supported for the parameter value. This parameter is valid only when the value type is string.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>64</para>
                    /// </summary>
                    [NameInMap("maxLength")]
                    [Validation(Required=false)]
                    public int? MaxLength { get; set; }

                    /// <summary>
                    /// <para>The maximum value supported for the parameter. This parameter is valid only when the value type is int32, int64, or float.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>65535</para>
                    /// </summary>
                    [NameInMap("maxValue")]
                    [Validation(Required=false)]
                    public string MaxValue { get; set; }

                    /// <summary>
                    /// <para>The minimum length supported for the parameter value. This parameter is valid only when the value type is string.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>8</para>
                    /// </summary>
                    [NameInMap("minLength")]
                    [Validation(Required=false)]
                    public int? MinLength { get; set; }

                    /// <summary>
                    /// <para>The minimum value supported for the parameter. This parameter is valid only when the value type is int32, int64, or float.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("minValue")]
                    [Validation(Required=false)]
                    public string MinValue { get; set; }

                    /// <summary>
                    /// <para>The parameter name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>enable-gzip</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the parameter is read-only.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("readOnly")]
                    [Validation(Required=false)]
                    public bool? ReadOnly { get; set; }

                    /// <summary>
                    /// <para>The regular expression that the parameter value must match. This parameter is valid only when the value type is string.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[a-z].*</para>
                    /// </summary>
                    [NameInMap("regex")]
                    [Validation(Required=false)]
                    public string Regex { get; set; }

                    /// <summary>
                    /// <para>The list of supported options for the parameter value.</para>
                    /// </summary>
                    [NameInMap("valueOptions")]
                    [Validation(Required=false)]
                    public List<ListGatewayFeaturesResponseBodyDataItemsDefinitionValueOptions> ValueOptions { get; set; }
                    public class ListGatewayFeaturesResponseBodyDataItemsDefinitionValueOptions : TeaModel {
                        /// <summary>
                        /// <para>The key used to pass the parameter.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>KEEP_UNCHANGED</para>
                        /// </summary>
                        [NameInMap("key")]
                        [Validation(Required=false)]
                        public string Key { get; set; }

                        /// <summary>
                        /// <para>The display value.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Keep unchanged</para>
                        /// </summary>
                        [NameInMap("label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                    }

                    /// <summary>
                    /// <para>The supported types of the parameter value. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>bool: Boolean.</description></item>
                    /// <item><description>string: String.</description></item>
                    /// <item><description>int32: 32-bit integer.</description></item>
                    /// <item><description>int64: 64-bit integer.</description></item>
                    /// <item><description>json: JSON format.</description></item>
                    /// <item><description>array: JSON array format.</description></item>
                    /// <item><description>float: Floating-point number.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>bool</para>
                    /// </summary>
                    [NameInMap("valueType")]
                    [Validation(Required=false)]
                    public string ValueType { get; set; }

                    /// <summary>
                    /// <para>The unit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>byte</para>
                    /// </summary>
                    [NameInMap("valueUnit")]
                    [Validation(Required=false)]
                    public string ValueUnit { get; set; }

                }

                /// <summary>
                /// <para>The parameter value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>&quot;true&quot;</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public string Value { get; set; }

                /// <summary>
                /// <para>The current value state. This field is returned only for the client address preservation parameter of managed Internet-facing NLB instances. Determined indicates that the value is true or false. Undetermined indicates that the value is undetermined and omitted, and the existing configuration is retained. This field is omitted for other parameters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Determined</para>
                /// </summary>
                [NameInMap("valueState")]
                [Validation(Required=false)]
                public string ValueState { get; set; }

            }

        }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>393E2630-DBE7-5221-AB35-9E740675491A</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
