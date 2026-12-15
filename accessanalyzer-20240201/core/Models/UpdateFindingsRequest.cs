// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class UpdateFindingsRequest : TeaModel {
        /// <summary>
        /// <para>The analyzer name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MyAnalyzer</para>
        /// </summary>
        [NameInMap("AnalyzerName")]
        [Validation(Required=false)]
        public string AnalyzerName { get; set; }

        /// <summary>
        /// <para>The list of finding IDs to update.</para>
        /// </summary>
        [NameInMap("FindingIds")]
        [Validation(Required=false)]
        public List<string> FindingIds { get; set; }

        /// <summary>
        /// <para>Updates the status of all findings under the specified resource by resource ARN.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:oss:oss-cn-hangzhou:1234567890:my-bucket</para>
        /// </summary>
        [NameInMap("ResourceArn")]
        [Validation(Required=false)]
        public string ResourceArn { get; set; }

        /// <summary>
        /// <para>The target status to update to.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Archived</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
