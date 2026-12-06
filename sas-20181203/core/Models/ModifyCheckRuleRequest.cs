// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyCheckRuleRequest : TeaModel {
        /// <summary>
        /// <para>The list of instances to be added in this rule update. If no instances need to be added, you do not need to specify this parameter.</para>
        /// </summary>
        [NameInMap("AddInstanceList")]
        [Validation(Required=false)]
        public List<ModifyCheckRuleRequestAddInstanceList> AddInstanceList { get; set; }
        public class ModifyCheckRuleRequestAddInstanceList : TeaModel {
            /// <summary>
            /// <para>The instance ID of the asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-wz9g8ljygfqs1ez3****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The region ID of the asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

        }

        /// <summary>
        /// <para>The list of instances to be removed in this rule update. If no instances need to be removed, you do not need to specify this parameter.</para>
        /// </summary>
        [NameInMap("DeleteInstanceList")]
        [Validation(Required=false)]
        public List<ModifyCheckRuleRequestDeleteInstanceList> DeleteInstanceList { get; set; }
        public class ModifyCheckRuleRequestDeleteInstanceList : TeaModel {
            /// <summary>
            /// <para>The instance ID of the asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-8vb0e8qdaj0yyxjo****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The region ID of the asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

        }

        /// <summary>
        /// <para>The end time when the whitelist takes effect. The value is a UNIX timestamp in milliseconds. This parameter is required when EffectType is set to CUSTOM.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1774915200000</para>
        /// </summary>
        [NameInMap("EffectEndTime")]
        [Validation(Required=false)]
        public long? EffectEndTime { get; set; }

        /// <summary>
        /// <para>The start time when the whitelist takes effect. The value is a UNIX timestamp in milliseconds. This parameter is required when EffectType is set to CUSTOM.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1767225600000</para>
        /// </summary>
        [NameInMap("EffectStartTime")]
        [Validation(Required=false)]
        public long? EffectStartTime { get; set; }

        /// <summary>
        /// <para>The whitelist effective mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CUSTOM</para>
        /// </summary>
        [NameInMap("EffectType")]
        [Validation(Required=false)]
        public string EffectType { get; set; }

        /// <summary>
        /// <para>The remark.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testRemark</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The rule ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/2590599.html">ListCheckRule</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9000**</para>
        /// </summary>
        [NameInMap("RuleId")]
        [Validation(Required=false)]
        public long? RuleId { get; set; }

        /// <summary>
        /// <para>The rule type. Default value: <b>WHITE</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>WHITE</b>: Adds to the whitelist.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>WHITE</para>
        /// </summary>
        [NameInMap("RuleType")]
        [Validation(Required=false)]
        public string RuleType { get; set; }

        /// <summary>
        /// <para>The effective scope of the modified rule:</para>
        /// <list type="bullet">
        /// <item><description><b>INSTNACE</b>: instance.</description></item>
        /// <item><description><b>ITEM</b>: check item.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>INSTANCE</para>
        /// </summary>
        [NameInMap("ScopeType")]
        [Validation(Required=false)]
        public string ScopeType { get; set; }

    }

}
