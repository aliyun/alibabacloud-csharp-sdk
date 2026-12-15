// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class Schema : TeaModel {
        /// <summary>
        /// <para>The comment information of the table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>description</para>
        /// </summary>
        [NameInMap("comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

        /// <summary>
        /// <para>The list of field definitions for the table.</para>
        /// </summary>
        [NameInMap("fields")]
        [Validation(Required=false)]
        public List<DataField> Fields { get; set; }

        /// <summary>
        /// <para>The list of configuration parameters for the table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;bucket&quot;:&quot;5&quot;}</para>
        /// </summary>
        [NameInMap("options")]
        [Validation(Required=false)]
        public Dictionary<string, string> Options { get; set; }

        /// <summary>
        /// <para>The list of partition field names for the table.</para>
        /// </summary>
        [NameInMap("partitionKeys")]
        [Validation(Required=false)]
        public List<string> PartitionKeys { get; set; }

        /// <summary>
        /// <para>The list of primary key field names for the table.</para>
        /// </summary>
        [NameInMap("primaryKeys")]
        [Validation(Required=false)]
        public List<string> PrimaryKeys { get; set; }

    }

}
