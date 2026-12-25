// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeSecurityEventOperationsResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID. Alibaba Cloud generates a unique identifier for each request to help troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B7A2000F-497E-5DA0-B14D-615CD410DD7E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of details about the operations for handling the alert event.</para>
        /// </summary>
        [NameInMap("SecurityEventOperationsResponse")]
        [Validation(Required=false)]
        public List<DescribeSecurityEventOperationsResponseBodySecurityEventOperationsResponse> SecurityEventOperationsResponse { get; set; }
        public class DescribeSecurityEventOperationsResponseBodySecurityEventOperationsResponse : TeaModel {
            /// <summary>
            /// <para>The list of whitelist configurations for precise defense.</para>
            /// </summary>
            [NameInMap("MappingMarkFields")]
            [Validation(Required=false)]
            public List<DescribeSecurityEventOperationsResponseBodySecurityEventOperationsResponseMappingMarkFields> MappingMarkFields { get; set; }
            public class DescribeSecurityEventOperationsResponseBodySecurityEventOperationsResponseMappingMarkFields : TeaModel {
                /// <summary>
                /// <para>The description of the whitelist configuration for precise defense.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>Specifies whether the value of the current whitelisted field can be modified. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>CUSTOM</b>: modifiable</description></item>
                /// <item><description><b>SYSTEM</b>: not modifiable</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>CUSTOM</para>
                /// </summary>
                [NameInMap("FillType")]
                [Validation(Required=false)]
                public string FillType { get; set; }

                /// <summary>
                /// <para>The maximum length of the value for the whitelist configuration of precise defense.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2048</para>
                /// </summary>
                [NameInMap("MaxLength")]
                [Validation(Required=false)]
                public int? MaxLength { get; set; }

                /// <summary>
                /// <para>The minimum length of the value for the whitelist configuration of precise defense.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1024</para>
                /// </summary>
                [NameInMap("MinLength")]
                [Validation(Required=false)]
                public int? MinLength { get; set; }

                /// <summary>
                /// <para>The name of the field that can be whitelisted for precise defense.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pid</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>Specifies whether the parameter is required. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: required</description></item>
                /// <item><description><b>false</b>: not required</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Required")]
                [Validation(Required=false)]
                public bool? Required { get; set; }

                /// <summary>
                /// <para>The display name of the field to be whitelisted in the whitelist rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pid</para>
                /// </summary>
                [NameInMap("ShowName")]
                [Validation(Required=false)]
                public string ShowName { get; set; }

                /// <summary>
                /// <para>The display name of the field that can be whitelisted for precise defense.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1791</para>
                /// </summary>
                [NameInMap("ShowValue")]
                [Validation(Required=false)]
                public string ShowValue { get; set; }

                /// <summary>
                /// <para>The value of the field that can be whitelisted for precise defense.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1791</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The list of configurations for the <b>advance_mark_mis_info</b> operation.</para>
            /// </summary>
            [NameInMap("MarkField")]
            [Validation(Required=false)]
            public List<DescribeSecurityEventOperationsResponseBodySecurityEventOperationsResponseMarkField> MarkField { get; set; }
            public class DescribeSecurityEventOperationsResponseBodySecurityEventOperationsResponseMarkField : TeaModel {
                /// <summary>
                /// <para>The name of the field to be whitelisted in the configured whitelist rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>file path</para>
                /// </summary>
                [NameInMap("FiledAliasName")]
                [Validation(Required=false)]
                public string FiledAliasName { get; set; }

                /// <summary>
                /// <para>The field to be whitelisted in the configured whitelist rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>gmtModified</para>
                /// </summary>
                [NameInMap("FiledName")]
                [Validation(Required=false)]
                public string FiledName { get; set; }

                /// <summary>
                /// <para>The wildcard in the configured whitelist rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>contains</b>: contains</description></item>
                /// <item><description><b>notContains</b>: does not contain</description></item>
                /// <item><description><b>regex</b>: regular expression</description></item>
                /// <item><description><b>strEqual</b>: equals</description></item>
                /// <item><description><b>strNotEqual</b>: does not equal</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>contains</para>
                /// </summary>
                [NameInMap("MarkMisType")]
                [Validation(Required=false)]
                public string MarkMisType { get; set; }

                /// <summary>
                /// <para>The rule value of the configured whitelist rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2022-04-25 10:11:04</para>
                /// </summary>
                [NameInMap("MarkMisValue")]
                [Validation(Required=false)]
                public string MarkMisValue { get; set; }

                /// <summary>
                /// <para>The specific operations supported for adding to the whitelist.</para>
                /// </summary>
                [NameInMap("SupportedMisType")]
                [Validation(Required=false)]
                public List<string> SupportedMisType { get; set; }

                /// <summary>
                /// <para>The UUID of the server where the alert event occurred.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3d6b4a75-c28f-447b-9142-38f6252c****</para>
                /// </summary>
                [NameInMap("Uuid")]
                [Validation(Required=false)]
                public string Uuid { get; set; }

            }

            /// <summary>
            /// <para>The list of available configuration types for the whitelist operation.</para>
            /// </summary>
            [NameInMap("MarkFieldsSource")]
            [Validation(Required=false)]
            public List<DescribeSecurityEventOperationsResponseBodySecurityEventOperationsResponseMarkFieldsSource> MarkFieldsSource { get; set; }
            public class DescribeSecurityEventOperationsResponseBodySecurityEventOperationsResponseMarkFieldsSource : TeaModel {
                /// <summary>
                /// <para>The name of the field to be whitelisted in the whitelist rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>file path</para>
                /// </summary>
                [NameInMap("FiledAliasName")]
                [Validation(Required=false)]
                public string FiledAliasName { get; set; }

                /// <summary>
                /// <para>The field to be whitelisted in the whitelist rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>gmtModified</para>
                /// </summary>
                [NameInMap("FiledName")]
                [Validation(Required=false)]
                public string FiledName { get; set; }

                /// <summary>
                /// <para>The rule value for configuring the whitelist rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>contains</para>
                /// </summary>
                [NameInMap("MarkMisValue")]
                [Validation(Required=false)]
                public string MarkMisValue { get; set; }

                /// <summary>
                /// <para>The specific operations supported for adding to the whitelist.</para>
                /// </summary>
                [NameInMap("SupportedMisType")]
                [Validation(Required=false)]
                public List<string> SupportedMisType { get; set; }

            }

            /// <summary>
            /// <para>The operation for handling the alert. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>block_ip</b>: block</description></item>
            /// <item><description><b>advance_mark_mis_info</b>: add to whitelist</description></item>
            /// <item><description><b>ignore</b>: ignore</description></item>
            /// <item><description><b>manual_handled</b>: manually handled</description></item>
            /// <item><description><b>kill_process</b>: terminate process</description></item>
            /// <item><description><b>cleanup</b>: deep scan and remove</description></item>
            /// <item><description><b>kill_and_quara</b>: virus scan and removal</description></item>
            /// <item><description><b>disable_malicious_defense</b>: disable malicious behavior defense</description></item>
            /// <item><description><b>client_problem_check</b>: troubleshoot</description></item>
            /// <item><description><b>quara</b>: quarantine</description></item>
            /// <item><description><b>defense_mark_mis_info</b>: defend without notification</description></item>
            /// <item><description><b>rm_defense_mark_mis_info</b>: enable message notification</description></item>
            /// <item><description><b>rm_mark_mis_info</b>: remove from whitelist</description></item>
            /// <item><description><b>cancle_manual</b>: cancel manual handling</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>advance_mark_mis_info</para>
            /// </summary>
            [NameInMap("OperationCode")]
            [Validation(Required=false)]
            public string OperationCode { get; set; }

            /// <summary>
            /// <para>The configuration of the sub-operation for handling the alert event.</para>
            /// <remarks>
            /// <para>This parameter is required only when the value of <b>OperationCode</b> is <b>kill_and_quara</b> or <b>block_ip</b>. If <b>OperationCode</b> is set to other values, this parameter can be left empty.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;expireTime&quot;:1641566807783}</para>
            /// </summary>
            [NameInMap("OperationParams")]
            [Validation(Required=false)]
            public string OperationParams { get; set; }

            /// <summary>
            /// <para>Specifies whether the current edition of Security Center allows you to handle this alert. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: allowed</description></item>
            /// <item><description><b>false</b>: not allowed</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("UserCanOperate")]
            [Validation(Required=false)]
            public bool? UserCanOperate { get; set; }

        }

    }

}
