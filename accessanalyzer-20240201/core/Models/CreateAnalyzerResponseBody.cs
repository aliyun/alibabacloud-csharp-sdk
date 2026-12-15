// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class CreateAnalyzerResponseBody : TeaModel {
        /// <summary>
        /// <para>The Alibaba Cloud Resource Name (ARN) of the Analyzer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:accessanalyzer:cn-hangzhou:123456789012:analyzer/my-analyzer</para>
        /// </summary>
        [NameInMap("AnalyzerArn")]
        [Validation(Required=false)]
        public string AnalyzerArn { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D1936189-2F04-56BE-868F-C06A0417E9EB</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
