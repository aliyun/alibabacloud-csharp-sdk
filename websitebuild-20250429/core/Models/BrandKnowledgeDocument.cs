// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeDocument : TeaModel {
        [NameInMap("ContentSufficient")]
        [Validation(Required=false)]
        public bool? ContentSufficient { get; set; }

        [NameInMap("ContentType")]
        [Validation(Required=false)]
        public string ContentType { get; set; }

        [NameInMap("CreatedAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        [NameInMap("Deletable")]
        [Validation(Required=false)]
        public bool? Deletable { get; set; }

        [NameInMap("DisplayTitle")]
        [Validation(Required=false)]
        public string DisplayTitle { get; set; }

        [NameInMap("DocCategory")]
        [Validation(Required=false)]
        public string DocCategory { get; set; }

        [NameInMap("DocumentId")]
        [Validation(Required=false)]
        public string DocumentId { get; set; }

        [NameInMap("Enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        [NameInMap("FileSize")]
        [Validation(Required=false)]
        public long? FileSize { get; set; }

        [NameInMap("KeyTopics")]
        [Validation(Required=false)]
        public List<string> KeyTopics { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>bkb_example001</para>
        /// </summary>
        [NameInMap("KnowledgeBaseId")]
        [Validation(Required=false)]
        public string KnowledgeBaseId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>bkm_example001</para>
        /// </summary>
        [NameInMap("MaterialId")]
        [Validation(Required=false)]
        public string MaterialId { get; set; }

        [NameInMap("OneLineSummary")]
        [Validation(Required=false)]
        public string OneLineSummary { get; set; }

        [NameInMap("OriginalName")]
        [Validation(Required=false)]
        public string OriginalName { get; set; }

        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        [NameInMap("ReadyAt")]
        [Validation(Required=false)]
        public long? ReadyAt { get; set; }

        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        [NameInMap("StatusMessage")]
        [Validation(Required=false)]
        public string StatusMessage { get; set; }

        [NameInMap("SummaryErrorCode")]
        [Validation(Required=false)]
        public string SummaryErrorCode { get; set; }

        [NameInMap("SummaryStatus")]
        [Validation(Required=false)]
        public string SummaryStatus { get; set; }

        [NameInMap("UpdatedAt")]
        [Validation(Required=false)]
        public long? UpdatedAt { get; set; }

    }

}
