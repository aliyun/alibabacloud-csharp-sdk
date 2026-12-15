// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomReview : TeaModel {
        /// <summary>
        /// <para>The approval comments or rejection reasons provided by the reviewer, up to 1,024 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SQL aggregation granularity and row limit validation passed</para>
        /// </summary>
        [NameInMap("comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

        /// <summary>
        /// <para>The time when the approval record was submitted. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735693200000</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>The approval decision made by the participant. Valid values: APPROVE (approved) and REJECT (rejected).</para>
        /// 
        /// <b>Example:</b>
        /// <para>APPROVE</para>
        /// </summary>
        [NameInMap("decision")]
        [Validation(Required=false)]
        public string Decision { get; set; }

        /// <summary>
        /// <para>The alias of the participant who submitted the approval record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>partner_b</para>
        /// </summary>
        [NameInMap("reviewerAlias")]
        [Validation(Required=false)]
        public string ReviewerAlias { get; set; }

        /// <summary>
        /// <para>The revision number of the analysis corresponding to this approval record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("revision")]
        [Validation(Required=false)]
        public int? Revision { get; set; }

    }

}
