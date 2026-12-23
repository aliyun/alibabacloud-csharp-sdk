// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class ModifyNisTrafficAnalyzerDataMappingRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the data source mapping to be modified. You can obtain the ID by calling ListNisTrafficAnalyzerDataMappings.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dm-1234567890abcdef****</para>
        /// </summary>
        [NameInMap("MappingId")]
        [Validation(Required=false)]
        public string MappingId { get; set; }

        /// <summary>
        /// <para>The new name of the mapping. If this parameter is omitted, is an empty string, or contains only whitespace characters, the original name remains unchanged. You cannot use these values to clear the name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-flowlog-production</para>
        /// </summary>
        [NameInMap("MappingName")]
        [Validation(Required=false)]
        public string MappingName { get; set; }

    }

}
