// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class SetTableStorageTierRequest : TeaModel {
        /// <summary>
        /// <para>The list of tables or partitions for which to set the storage tiers.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public List<SetTableStorageTierRequestBody> Body { get; set; }
        public class SetTableStorageTierRequestBody : TeaModel {
            /// <summary>
            /// <para>The partition expression, in the format of ds=20240101/region=cn. If this parameter is not specified, the operation is performed at the table level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ds=20261123/region=cn</para>
            /// </summary>
            [NameInMap("partitionSpec")]
            [Validation(Required=false)]
            public string PartitionSpec { get; set; }

            /// <summary>
            /// <para>The name of the schema. If this parameter is not specified, the default schema is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales</para>
            /// </summary>
            [NameInMap("schemaName")]
            [Validation(Required=false)]
            public string SchemaName { get; set; }

            /// <summary>
            /// <para>The target storage tier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>lowfrequency</para>
            /// </summary>
            [NameInMap("storageTier")]
            [Validation(Required=false)]
            public string StorageTier { get; set; }

            /// <summary>
            /// <para>The name of the table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>order_detail</para>
            /// </summary>
            [NameInMap("tableName")]
            [Validation(Required=false)]
            public string TableName { get; set; }

        }

    }

}
