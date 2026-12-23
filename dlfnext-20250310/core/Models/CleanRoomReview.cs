// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomReview : TeaModel {
        /// <summary>
        /// <para>审批方填写的审批意见或拒绝原因，最长 1024 个字符。</para>
        /// 
        /// <b>Example:</b>
        /// <para>SQL 聚合粒度与行数上限校验通过</para>
        /// </summary>
        [NameInMap("comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

        /// <summary>
        /// <para>提交该审批记录的时间，Unix 毫秒时间戳。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735693200000</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>参与方给出的审批决定，取值：APPROVE（同意）、REJECT（拒绝）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>APPROVE</para>
        /// </summary>
        [NameInMap("decision")]
        [Validation(Required=false)]
        public string Decision { get; set; }

        /// <summary>
        /// <para>提交该审批记录的参与方别名。</para>
        /// 
        /// <b>Example:</b>
        /// <para>partner_b</para>
        /// </summary>
        [NameInMap("reviewerAlias")]
        [Validation(Required=false)]
        public string ReviewerAlias { get; set; }

        /// <summary>
        /// <para>该审批记录对应的分析修订版本号。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("revision")]
        [Validation(Required=false)]
        public int? Revision { get; set; }

    }

}
