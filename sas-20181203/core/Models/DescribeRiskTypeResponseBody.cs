// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeRiskTypeResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F22037B5-FCE4-5178-A9E7-71798E1F9270</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The baseline types.</para>
        /// </summary>
        [NameInMap("RiskTypes")]
        [Validation(Required=false)]
        public List<DescribeRiskTypeResponseBodyRiskTypes> RiskTypes { get; set; }
        public class DescribeRiskTypeResponseBodyRiskTypes : TeaModel {
            /// <summary>
            /// <para>The alias of the baseline type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Redis unauthorized access high exploit vulnerability risk</para>
            /// </summary>
            [NameInMap("Alias")]
            [Validation(Required=false)]
            public string Alias { get; set; }

            /// <summary>
            /// <para>Indicates whether the current user edition has permissions on the category. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Yes.</description></item>
            /// <item><description><b>false</b>: No.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("AuthFlag")]
            [Validation(Required=false)]
            public bool? AuthFlag { get; set; }

            /// <summary>
            /// <para>The baseline subtypes.</para>
            /// </summary>
            [NameInMap("SubTypes")]
            [Validation(Required=false)]
            public List<DescribeRiskTypeResponseBodyRiskTypesSubTypes> SubTypes { get; set; }
            public class DescribeRiskTypeResponseBodyRiskTypesSubTypes : TeaModel {
                /// <summary>
                /// <para>The alias of the baseline subtype.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Redis unauthorized access high exploit vulnerability risk</para>
                /// </summary>
                [NameInMap("Alias")]
                [Validation(Required=false)]
                public string Alias { get; set; }

                /// <summary>
                /// <para>Indicates whether the current user edition has permissions on the baseline. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Yes.</description></item>
                /// <item><description><b>false</b>: No.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("AuthFlag")]
                [Validation(Required=false)]
                public bool? AuthFlag { get; set; }

                /// <summary>
                /// <para>The check details of the baseline subtype.</para>
                /// </summary>
                [NameInMap("CheckDetails")]
                [Validation(Required=false)]
                public List<DescribeRiskTypeResponseBodyRiskTypesSubTypesCheckDetails> CheckDetails { get; set; }
                public class DescribeRiskTypeResponseBodyRiskTypesSubTypesCheckDetails : TeaModel {
                    /// <summary>
                    /// <para>The description of the check item for the baseline subtype.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Set password expiration time, force regular modification of password, reduce password leakage and guess risk.Use non-password login (e.g. key pair) please ignore this item.</para>
                    /// </summary>
                    [NameInMap("CheckDesc")]
                    [Validation(Required=false)]
                    public string CheckDesc { get; set; }

                    /// <summary>
                    /// <para>The unique ID of the check item for the baseline subtype.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1299</para>
                    /// </summary>
                    [NameInMap("CheckId")]
                    [Validation(Required=false)]
                    public long? CheckId { get; set; }

                    /// <summary>
                    /// <para>The check item of the baseline subtype.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Ensure password expiration period is set.</para>
                    /// </summary>
                    [NameInMap("CheckItem")]
                    [Validation(Required=false)]
                    public string CheckItem { get; set; }

                    /// <summary>
                    /// <para>The rule details of the check item for the baseline subtype.</para>
                    /// </summary>
                    [NameInMap("Rules")]
                    [Validation(Required=false)]
                    public List<DescribeRiskTypeResponseBodyRiskTypesSubTypesCheckDetailsRules> Rules { get; set; }
                    public class DescribeRiskTypeResponseBodyRiskTypesSubTypesCheckDetailsRules : TeaModel {
                        /// <summary>
                        /// <para>Specifies whether the check item of the baseline subtype can be edited. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>0</b>: No.</description></item>
                        /// <item><description><b>1</b>: Yes.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("Optional")]
                        [Validation(Required=false)]
                        public int? Optional { get; set; }

                        /// <summary>
                        /// <para>The rule parameters of the check item for the baseline subtype.</para>
                        /// </summary>
                        [NameInMap("ParamList")]
                        [Validation(Required=false)]
                        public List<DescribeRiskTypeResponseBodyRiskTypesSubTypesCheckDetailsRulesParamList> ParamList { get; set; }
                        public class DescribeRiskTypeResponseBodyRiskTypesSubTypesCheckDetailsRulesParamList : TeaModel {
                            /// <summary>
                            /// <para>This value is empty when ParamType is set to 1. When ParamType is set to 2, this value indicates the available options.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>0,1,2,3</para>
                            /// </summary>
                            [NameInMap("EnumValue")]
                            [Validation(Required=false)]
                            public string EnumValue { get; set; }

                            /// <summary>
                            /// <para>The maximum value of the rule parameter for the check item of the baseline subtype.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>999</para>
                            /// </summary>
                            [NameInMap("MaxValue")]
                            [Validation(Required=false)]
                            public int? MaxValue { get; set; }

                            /// <summary>
                            /// <para>The minimum value of the rule parameter for the check item of the baseline subtype.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("MinValue")]
                            [Validation(Required=false)]
                            public int? MinValue { get; set; }

                            /// <summary>
                            /// <para>The default value of the configurable parameter for the custom check item.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>7</para>
                            /// </summary>
                            [NameInMap("ParamDefaultValue")]
                            [Validation(Required=false)]
                            public string ParamDefaultValue { get; set; }

                            /// <summary>
                            /// <para>The description of the rule parameter for the check item of the baseline subtype.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>The setting value is 0 means no definition, 1 means success, 2 means failure, 3 means success and failure</para>
                            /// </summary>
                            [NameInMap("ParamDesc")]
                            [Validation(Required=false)]
                            public string ParamDesc { get; set; }

                            /// <summary>
                            /// <para>The name of the rule parameter for the check item of the baseline subtype.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>range_val</para>
                            /// </summary>
                            [NameInMap("ParamName")]
                            [Validation(Required=false)]
                            public string ParamName { get; set; }

                            /// <summary>
                            /// <para>The configuration type of the rule parameter for the check item of the baseline subtype. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description><b>1</b>: input</description></item>
                            /// <item><description><b>2</b>: selection</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("ParamType")]
                            [Validation(Required=false)]
                            public int? ParamType { get; set; }

                        }

                        /// <summary>
                        /// <para>The description of the check item rule for the baseline subtype.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Please customize the password expiration time detection standard as</para>
                        /// </summary>
                        [NameInMap("RuleDesc")]
                        [Validation(Required=false)]
                        public string RuleDesc { get; set; }

                        /// <summary>
                        /// <para>The ID of the check item rule for the baseline subtype.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>audit.audit_policy.auditpolicychange.cus</para>
                        /// </summary>
                        [NameInMap("RuleId")]
                        [Validation(Required=false)]
                        public string RuleId { get; set; }

                    }

                }

                /// <summary>
                /// <para>The supported operating systems. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>windows</b></description></item>
                /// <item><description><b>linux</b></description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>linux</para>
                /// </summary>
                [NameInMap("SupportedOs")]
                [Validation(Required=false)]
                public string SupportedOs { get; set; }

                /// <summary>
                /// <para>The name of the baseline subtype.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hc_exploit_redis</para>
                /// </summary>
                [NameInMap("TypeName")]
                [Validation(Required=false)]
                public string TypeName { get; set; }

            }

            /// <summary>
            /// <para>The name of the baseline type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hc_exploit</para>
            /// </summary>
            [NameInMap("TypeName")]
            [Validation(Required=false)]
            public string TypeName { get; set; }

        }

    }

}
