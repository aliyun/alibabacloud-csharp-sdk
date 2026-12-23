// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class ModifyNisTrafficAnalyzerDataMappingResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the data source mapping involved in this operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dm-1234567890abcdef****</para>
        /// </summary>
        [NameInMap("MappingId")]
        [Validation(Required=false)]
        public string MappingId { get; set; }

        /// <summary>
        /// <para>The ID of the request. You can use the ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11111111-2222-3333-4444-555555555555</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
