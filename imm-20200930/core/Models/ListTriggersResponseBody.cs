// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class ListTriggersResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination token.</para>
        /// <para>If the total number of files exceeds the value of MaxResults, this token is used for pagination. The list of file information is returned in lexicographical order starting from NextToken.</para>
        /// <para>Leave this parameter empty when you call this operation for the first time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MTIzNDU2Nzg6aW1tdGVzdDpleGFtcGxlYnVja2V0OmRhdGFzZXQwMDE6b3NzOi8vZXhhbXBsZWJ1Y2tldC9zYW1wbGVvYmplY3QxLmpwZw==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F480BFAF-E778-5079-93AD-1E4631******</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of triggers.</para>
        /// </summary>
        [NameInMap("Triggers")]
        [Validation(Required=false)]
        public List<DataIngestion> Triggers { get; set; }

    }

}
