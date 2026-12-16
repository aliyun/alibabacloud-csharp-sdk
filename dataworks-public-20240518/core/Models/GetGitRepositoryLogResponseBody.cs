// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetGitRepositoryLogResponseBody : TeaModel {
        /// <summary>
        /// <para>The log text segment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("LogContent")]
        [Validation(Required=false)]
        public string LogContent { get; set; }

        /// <summary>
        /// <para>The byte offset for the next read.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("NextOffset")]
        [Validation(Required=false)]
        public long? NextOffset { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>request-id</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of bytes of the current log.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalLength")]
        [Validation(Required=false)]
        public long? TotalLength { get; set; }

    }

}
