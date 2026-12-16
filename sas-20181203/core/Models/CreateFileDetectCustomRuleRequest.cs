// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CreateFileDetectCustomRuleRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>all_bucket</para>
        /// </summary>
        [NameInMap("AssetSelectionFlag")]
        [Validation(Required=false)]
        public string AssetSelectionFlag { get; set; }

        [NameInMap("BucketList")]
        [Validation(Required=false)]
        public List<string> BucketList { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>检测到核心业务目录下的可疑脚本文件</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>WEBSHELL</para>
        /// </summary>
        [NameInMap("EventName")]
        [Validation(Required=false)]
        public string EventName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>核心业务目录检测规则</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>high</para>
        /// </summary>
        [NameInMap("RiskLevel")]
        [Validation(Required=false)]
        public string RiskLevel { get; set; }

        [NameInMap("RuleContent")]
        [Validation(Required=false)]
        public List<CreateFileDetectCustomRuleRequestRuleContent> RuleContent { get; set; }
        public class CreateFileDetectCustomRuleRequestRuleContent : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>PATH</para>
            /// </summary>
            [NameInMap("ItemType")]
            [Validation(Required=false)]
            public string ItemType { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>/root/1.sh</para>
            /// </summary>
            [NameInMap("ItemValue")]
            [Validation(Required=false)]
            public string ItemValue { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>contains</para>
            /// </summary>
            [NameInMap("Operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>OSS</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

    }

}
