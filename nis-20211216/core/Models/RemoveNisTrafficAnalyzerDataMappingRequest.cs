// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class RemoveNisTrafficAnalyzerDataMappingRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>dm-1234567890abcdef****</para>
        /// </summary>
        [NameInMap("MappingId")]
        [Validation(Required=false)]
        public string MappingId { get; set; }

    }

}
