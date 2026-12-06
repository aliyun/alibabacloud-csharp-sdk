// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListTablePartitionsRequest : TeaModel {
        /// <summary>
        /// <para>The pagination cursor. Pass the marker from the previous response to query the next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_next_marker</para>
        /// </summary>
        [NameInMap("marker")]
        [Validation(Required=false)]
        public string Marker { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return per page. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxItem")]
        [Validation(Required=false)]
        public int? MaxItem { get; set; }

        /// <summary>
        /// <para>The partition specification.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ds=20261101</para>
        /// </summary>
        [NameInMap("partitionSpec")]
        [Validation(Required=false)]
        public string PartitionSpec { get; set; }

        /// <summary>
        /// <para>The name of the target schema.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_schema</para>
        /// </summary>
        [NameInMap("schemaName")]
        [Validation(Required=false)]
        public string SchemaName { get; set; }

    }

}
