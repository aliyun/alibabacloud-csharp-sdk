// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CreateFileDetectCustomRuleRequest : TeaModel {
        /// <summary>
        /// <para>The asset scope. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>all_bucket</b>: All assets.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>all_bucket</para>
        /// </summary>
        [NameInMap("AssetSelectionFlag")]
        [Validation(Required=false)]
        public string AssetSelectionFlag { get; set; }

        /// <summary>
        /// <para>The list of buckets to which the rule applies.</para>
        /// </summary>
        [NameInMap("BucketList")]
        [Validation(Required=false)]
        public List<string> BucketList { get; set; }

        /// <summary>
        /// <para>The alert description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Suspicious script file detected in the core business directory</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the threat tag.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WEBSHELL</para>
        /// </summary>
        [NameInMap("EventName")]
        [Validation(Required=false)]
        public string EventName { get; set; }

        /// <summary>
        /// <para>The remark.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Detection rule for core business directories</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The risk level. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>high</b>: High risk.</para>
        /// </description></item>
        /// <item><description><para><b>medium</b>: Medium risk.</para>
        /// </description></item>
        /// <item><description><para><b>low</b>: Low risk.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>high</para>
        /// </summary>
        [NameInMap("RiskLevel")]
        [Validation(Required=false)]
        public string RiskLevel { get; set; }

        /// <summary>
        /// <para>The rule content.</para>
        /// </summary>
        [NameInMap("RuleContent")]
        [Validation(Required=false)]
        public List<CreateFileDetectCustomRuleRequestRuleContent> RuleContent { get; set; }
        public class CreateFileDetectCustomRuleRequestRuleContent : TeaModel {
            /// <summary>
            /// <para>The type of the matching item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>md5</b>: The MD5 hash of the file.</description></item>
            /// <item><description><b>sha256</b>: The SHA-256 hash of the file.</description></item>
            /// <item><description><b>path</b>: The file path.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PATH</para>
            /// </summary>
            [NameInMap("ItemType")]
            [Validation(Required=false)]
            public string ItemType { get; set; }

            /// <summary>
            /// <para>The value of the matching item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/root/1.sh</para>
            /// </summary>
            [NameInMap("ItemValue")]
            [Validation(Required=false)]
            public string ItemValue { get; set; }

            /// <summary>
            /// <para>The matching operator. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>str_equal</b>: Equal to.</description></item>
            /// <item><description><b>str_not_equal</b>: Not equal to.</description></item>
            /// <item><description><b>contains</b>: Contains.</description></item>
            /// <item><description><b>not_contains</b>: Does not contain.</description></item>
            /// <item><description><b>regex</b>: Regular expression match.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>contains</para>
            /// </summary>
            [NameInMap("Operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

        }

        /// <summary>
        /// <para>The type of the service to which the rule applies. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>OSS</b>: Object Storage Service (OSS).</description></item>
        /// <item><description><b>NAS</b>: File Storage NAS.</description></item>
        /// </list>
        /// <para>If you do not specify this parameter, the rule applies to file detection events of all service types.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OSS</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The enabling status of the rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Disabled.</description></item>
        /// <item><description><b>1</b>: Enabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

    }

}
