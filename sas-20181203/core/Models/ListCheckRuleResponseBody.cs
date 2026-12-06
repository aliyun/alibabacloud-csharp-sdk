// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListCheckRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The check rules.</para>
        /// </summary>
        [NameInMap("CheckRules")]
        [Validation(Required=false)]
        public List<ListCheckRuleResponseBodyCheckRules> CheckRules { get; set; }
        public class ListCheckRuleResponseBodyCheckRules : TeaModel {
            /// <summary>
            /// <para>The UID of the current user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>176316827610****</para>
            /// </summary>
            [NameInMap("AliUid")]
            [Validation(Required=false)]
            public long? AliUid { get; set; }

            /// <summary>
            /// <para>The subtype of the cloud service.</para>
            /// <remarks>
            /// <para>For more information about the specific meaning, refer to the AssetSubType parameter in the <a href="~~GetCloudAssetCriteria~~">GetCloudAssetCriteria</a> operation.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AssetSubType")]
            [Validation(Required=false)]
            public int? AssetSubType { get; set; }

            /// <summary>
            /// <para>The type of the cloud asset.</para>
            /// <remarks>
            /// <para>For more information about the specific meaning, refer to the AssetType parameter in the <a href="~~GetCloudAssetCriteria~~">GetCloudAssetCriteria</a> operation.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AssetType")]
            [Validation(Required=false)]
            public int? AssetType { get; set; }

            /// <summary>
            /// <para>The ID of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>77</para>
            /// </summary>
            [NameInMap("CheckId")]
            [Validation(Required=false)]
            public long? CheckId { get; set; }

            /// <summary>
            /// <para>The section display name of the check item.</para>
            /// </summary>
            [NameInMap("CheckPolicies")]
            [Validation(Required=false)]
            public List<ListCheckRuleResponseBodyCheckRulesCheckPolicies> CheckPolicies { get; set; }
            public class ListCheckRuleResponseBodyCheckRulesCheckPolicies : TeaModel {
                /// <summary>
                /// <para>The section display name of the check item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Access Control</para>
                /// </summary>
                [NameInMap("sectionShowName")]
                [Validation(Required=false)]
                public string SectionShowName { get; set; }

            }

            /// <summary>
            /// <para>The name of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Check for IPS Whitelist on CEN (Enterprise Edition) Tab</para>
            /// </summary>
            [NameInMap("CheckShowName")]
            [Validation(Required=false)]
            public string CheckShowName { get; set; }

            /// <summary>
            /// <para>The effective end time of the whitelist. The value is a UNIX timestamp in milliseconds. A value of -1 indicates that the whitelist takes effect permanently.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1774915200000</para>
            /// </summary>
            [NameInMap("EffectEndTime")]
            [Validation(Required=false)]
            public long? EffectEndTime { get; set; }

            /// <summary>
            /// <para>The effective start time of the whitelist. The value is a UNIX timestamp in milliseconds. A value of -1 indicates that the whitelist takes effect permanently.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1767225600000</para>
            /// </summary>
            [NameInMap("EffectStartTime")]
            [Validation(Required=false)]
            public long? EffectStartTime { get; set; }

            /// <summary>
            /// <para>The effective status of the whitelist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EFFECTIVE</para>
            /// </summary>
            [NameInMap("EffectStatus")]
            [Validation(Required=false)]
            public string EffectStatus { get; set; }

            /// <summary>
            /// <para>The effective mode of the whitelist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CUSTOM</para>
            /// </summary>
            [NameInMap("EffectType")]
            [Validation(Required=false)]
            public string EffectType { get; set; }

            /// <summary>
            /// <para>The asset subtype of the cloud service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INSTANCE</para>
            /// </summary>
            [NameInMap("InstanceSubType")]
            [Validation(Required=false)]
            public string InstanceSubType { get; set; }

            /// <summary>
            /// <para>The asset type of the cloud service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public string InstanceType { get; set; }

            /// <summary>
            /// <para>The remarks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>remark</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The ID of the rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8000**</para>
            /// </summary>
            [NameInMap("RuleId")]
            [Validation(Required=false)]
            public long? RuleId { get; set; }

            /// <summary>
            /// <para>The rule type. Default value: <b>WHITE</b>. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>WHITE</b>: Whitelist.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>WHITE</para>
            /// </summary>
            [NameInMap("RuleType")]
            [Validation(Required=false)]
            public string RuleType { get; set; }

            /// <summary>
            /// <para>The effective scope of the rule. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>INSTNACE</b>: Instance.</description></item>
            /// <item><description><b>ITEM</b>: Check item.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>INSTANCE</para>
            /// </summary>
            [NameInMap("ScopeType")]
            [Validation(Required=false)]
            public string ScopeType { get; set; }

            /// <summary>
            /// <para>The server vendor. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Alibaba Cloud asset.</description></item>
            /// <item><description><b>1</b>: Asset outside the cloud.</description></item>
            /// <item><description><b>2</b>: IDC asset.</description></item>
            /// <item><description><b>3</b>, <b>4</b>, <b>5</b>, and <b>7</b>: Assets of other cloud providers.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Vendor")]
            [Validation(Required=false)]
            public int? Vendor { get; set; }

            /// <summary>
            /// <para>The name of the server service provider.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ALIYUN</para>
            /// </summary>
            [NameInMap("VendorName")]
            [Validation(Required=false)]
            public string VendorName { get; set; }

        }

        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListCheckRuleResponseBodyPageInfo PageInfo { get; set; }
        public class ListCheckRuleResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries returned on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The page number of the current page returned for a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The maximum number of entries returned per page for a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>52870893-48A7-5A9E-9E05-6253E5B6****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
