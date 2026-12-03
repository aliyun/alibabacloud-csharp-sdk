// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetCheckDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The help information for the check item.</para>
        /// </summary>
        [NameInMap("AssistInfo")]
        [Validation(Required=false)]
        public GetCheckDetailResponseBodyAssistInfo AssistInfo { get; set; }
        public class GetCheckDetailResponseBodyAssistInfo : TeaModel {
            /// <summary>
            /// <para>The link to the help information when the help information type is link.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://www.alibabacloud.com/help/en/resource-access-management/latest/faq-about-ram-users">https://www.alibabacloud.com/help/en/resource-access-management/latest/faq-about-ram-users</a></para>
            /// </summary>
            [NameInMap("Link")]
            [Validation(Required=false)]
            public string Link { get; set; }

            /// <summary>
            /// <para>The type of the help information for the check item risk. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>text</b>: text</description></item>
            /// <item><description><b>link</b>: link</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>text</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The text content of the help information when the help information type is text.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Configure an IP address whitelist</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The list of custom configuration items for the check item.</para>
        /// </summary>
        [NameInMap("CustomConfigs")]
        [Validation(Required=false)]
        public List<GetCheckDetailResponseBodyCustomConfigs> CustomConfigs { get; set; }
        public class GetCheckDetailResponseBodyCustomConfigs : TeaModel {
            /// <summary>
            /// <para>The default string value of the custom configuration item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("DefaultValue")]
            [Validation(Required=false)]
            public string DefaultValue { get; set; }

            /// <summary>
            /// <para>The name of the custom configuration item. The name is unique within the same check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SessionTimeMax</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The internationalized display name of the custom configuration item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Maximum session time</para>
            /// </summary>
            [NameInMap("ShowName")]
            [Validation(Required=false)]
            public string ShowName { get; set; }

            /// <summary>
            /// <para>The JSON string that defines the type of the custom configuration item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;type&quot;:&quot;NUMBER&quot;,&quot;range&quot;:[1,24]}</para>
            /// </summary>
            [NameInMap("TypeDefine")]
            [Validation(Required=false)]
            public string TypeDefine { get; set; }

            /// <summary>
            /// <para>The user-configured string value of the custom configuration item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The description of the check item.</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public GetCheckDetailResponseBodyDescription Description { get; set; }
        public class GetCheckDetailResponseBodyDescription : TeaModel {
            /// <summary>
            /// <para>The link to the check item description.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://www.alibabacloud.com/help/en/object-storage-service/latest/tutorial-implement-data-sharing-across-departments-based-on-bucket-policies">https://www.alibabacloud.com/help/en/object-storage-service/latest/tutorial-implement-data-sharing-across-departments-based-on-bucket-policies</a></para>
            /// </summary>
            [NameInMap("Link")]
            [Validation(Required=false)]
            public string Link { get; set; }

            /// <summary>
            /// <para>The type of the description. The value is fixed to text.</para>
            /// 
            /// <b>Example:</b>
            /// <para>text</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The detailed information of the check item description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The MSE instance does not enable authentication by default. If public network access is enabled at the same time, the data in the configuration center may be dragged and there is a security risk.</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <remarks>
        /// <para>Notice: This parameter is deprecated.</notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RepairReset")]
        [Validation(Required=false)]
        [Obsolete]
        public string RepairReset { get; set; }

        /// <summary>
        /// <para>The detailed repair settings for the check item.</para>
        /// </summary>
        [NameInMap("RepairSetting")]
        [Validation(Required=false)]
        public GetCheckDetailResponseBodyRepairSetting RepairSetting { get; set; }
        public class GetCheckDetailResponseBodyRepairSetting : TeaModel {
            /// <summary>
            /// <para>The description of the repair flow.</para>
            /// </summary>
            [NameInMap("FlowStep")]
            [Validation(Required=false)]
            public List<GetCheckDetailResponseBodyRepairSettingFlowStep> FlowStep { get; set; }
            public class GetCheckDetailResponseBodyRepairSettingFlowStep : TeaModel {
                /// <summary>
                /// <para>The descriptive text of the repair flow step.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The first step is to open the calling interface.</para>
                /// </summary>
                [NameInMap("ShowText")]
                [Validation(Required=false)]
                public string ShowText { get; set; }

                /// <summary>
                /// <para>The sequence number of the repair flow step.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Step")]
                [Validation(Required=false)]
                public string Step { get; set; }

            }

            /// <summary>
            /// <para>The input parameter configuration information supported for the check item repair.</para>
            /// </summary>
            [NameInMap("RepairConfigs")]
            [Validation(Required=false)]
            public List<GetCheckDetailResponseBodyRepairSettingRepairConfigs> RepairConfigs { get; set; }
            public class GetCheckDetailResponseBodyRepairSettingRepairConfigs : TeaModel {
                /// <summary>
                /// <para>Specifies whether the parameter type is displayed in the console. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: Displays the parameter values for rollback and real-time assets.</description></item>
                /// <item><description>1: Displays only the real-time values of the corresponding parameters for the asset.</description></item>
                /// <item><description>2: Not displayed in the console.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("ConsoleParamType")]
                [Validation(Required=false)]
                public string ConsoleParamType { get; set; }

                /// <summary>
                /// <para>Specifies whether the repair parameter supports custom user configuration. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Supported.</description></item>
                /// <item><description><b>false</b>: Not supported.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("CustomFlag")]
                [Validation(Required=false)]
                public bool? CustomFlag { get; set; }

                /// <summary>
                /// <para>Specifies whether the data is encrypted. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: No encryption is required.</description></item>
                /// <item><description>1: Encrypted transmission is required. </description></item>
                /// <item><description>2: Encrypted transmission and secondary user confirmation are required.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("DataTransformType")]
                [Validation(Required=false)]
                public string DataTransformType { get; set; }

                /// <summary>
                /// <para>The default string value of the repair configuration parameter.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("DefaultValue")]
                [Validation(Required=false)]
                public string DefaultValue { get; set; }

                /// <summary>
                /// <para>Specifies whether the user needs to fill in this parameter. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: The parameter has a default value.</description></item>
                /// <item><description>1: The parameter does not have a default value, and the user must fill it in.</description></item>
                /// <item><description>2: The parameter can be empty.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("EmptyParamSwitch")]
                [Validation(Required=false)]
                public string EmptyParamSwitch { get; set; }

                /// <summary>
                /// <para>The array of other repair configuration parameters that are incompatible with this parameter.</para>
                /// </summary>
                [NameInMap("ExclusiveName")]
                [Validation(Required=false)]
                public List<string> ExclusiveName { get; set; }

                /// <summary>
                /// <para>The ID of the repair configuration flow.</para>
                /// 
                /// <b>Example:</b>
                /// <para>64312d3ee19d470a9b54393dab****</para>
                /// </summary>
                [NameInMap("FlowId")]
                [Validation(Required=false)]
                public string FlowId { get; set; }

                /// <summary>
                /// <para>The name of the custom repair parameter. The name is unique within the same check item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>navicat</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The display name of the user repair parameter settings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>port</para>
                /// </summary>
                [NameInMap("ShowName")]
                [Validation(Required=false)]
                public string ShowName { get; set; }

                /// <summary>
                /// <para>The JSON string that defines the type of the custom configuration item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;type&quot;:&quot;NUMBER&quot;,&quot;range&quot;:[1,24]}</para>
                /// </summary>
                [NameInMap("TypeDefine")]
                [Validation(Required=false)]
                public string TypeDefine { get; set; }

                /// <summary>
                /// <para>The usage type of the parameter. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Asset parameter required for repair.</description></item>
                /// <item><description>2: Parameter transmitted by the user during repair.</description></item>
                /// <item><description>3: Temporary parameter passed by the user.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("UsageType")]
                [Validation(Required=false)]
                public string UsageType { get; set; }

                /// <summary>
                /// <para>The user-configured string value of the repair parameter.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether a restart is required after the repair operation for the check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: A restart is required.</description></item>
            /// <item><description><b>false</b>: No restart is required.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("RepairReset")]
            [Validation(Required=false)]
            public bool? RepairReset { get; set; }

            /// <summary>
            /// <para>Specifies whether the check item supports the repair feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Supported.</description></item>
            /// <item><description><b>false</b>: Not supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("RepairSupport")]
            [Validation(Required=false)]
            public bool? RepairSupport { get; set; }

            /// <summary>
            /// <para>The type of repair supported by the check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Supports repair and rollback operations.</description></item>
            /// <item><description><b>2</b>: Supports repair but does not support rollback.</description></item>
            /// <item><description><b>3</b>: Redirects to a third-party platform for operations.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RepairSupportType")]
            [Validation(Required=false)]
            public int? RepairSupportType { get; set; }

        }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <remarks>
        /// <para>Notice: This parameter is deprecated.</notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RepairSupportType")]
        [Validation(Required=false)]
        [Obsolete]
        public int? RepairSupportType { get; set; }

        /// <summary>
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15A6ED6A-DBFE-5255-A248-289907809BEC</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The Solutions for the check item risk.</para>
        /// </summary>
        [NameInMap("Solution")]
        [Validation(Required=false)]
        public GetCheckDetailResponseBodySolution Solution { get; set; }
        public class GetCheckDetailResponseBodySolution : TeaModel {
            /// <summary>
            /// <para>The link to the Solutions when the Solutions type is link.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://www.alibabacloud.com/help/en/object-storage-service/latest/tutorial-implement-data-sharing-across-departments-based-on-bucket-policies">https://www.alibabacloud.com/help/en/object-storage-service/latest/tutorial-implement-data-sharing-across-departments-based-on-bucket-policies</a></para>
            /// </summary>
            [NameInMap("Link")]
            [Validation(Required=false)]
            public string Link { get; set; }

            /// <summary>
            /// <para>The type of the Solutions for the check item risk. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>text</b>: text</description></item>
            /// <item><description><b>link</b>: link</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>text</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The text content of the Solutions when the Solutions type is text.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Enter the MSE product console - registration and configuration center - instance list, click the corresponding instance name to enter the instance details, find the public network whitelist setting option in the basic information, and configure the whitelist according to business needs. It is forbidden to configure 0.0.0.0 or the whitelist as null.</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
