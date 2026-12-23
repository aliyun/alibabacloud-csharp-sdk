// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CatalogSummary : TeaModel {
        /// <summary>
        /// <para>The total number of metadata requests in the current month.</para>
        /// </summary>
        [NameInMap("apiVisitCountMonthly")]
        [Validation(Required=false)]
        public long? ApiVisitCountMonthly { get; set; }

        /// <summary>
        /// <para>The month-over-month (MoM) data for the total number of databases.</para>
        /// </summary>
        [NameInMap("databaseCount")]
        [Validation(Required=false)]
        public MoMValues DatabaseCount { get; set; }

        [NameInMap("fileAccessCountMonthly")]
        [Validation(Required=false)]
        public long? FileAccessCountMonthly { get; set; }

        /// <summary>
        /// <para>The date when the storage overview data was last updated.</para>
        /// </summary>
        [NameInMap("generatedDate")]
        [Validation(Required=false)]
        public string GeneratedDate { get; set; }

        [NameInMap("objTypeArchiveSize")]
        [Validation(Required=false)]
        public long? ObjTypeArchiveSize { get; set; }

        [NameInMap("objTypeColdArchiveSize")]
        [Validation(Required=false)]
        public long? ObjTypeColdArchiveSize { get; set; }

        [NameInMap("objTypeIaSize")]
        [Validation(Required=false)]
        public long? ObjTypeIaSize { get; set; }

        [NameInMap("objTypeStandardSize")]
        [Validation(Required=false)]
        public long? ObjTypeStandardSize { get; set; }

        /// <summary>
        /// <para>The MoM data for the total number of partitions.</para>
        /// </summary>
        [NameInMap("partitionCount")]
        [Validation(Required=false)]
        public MoMValues PartitionCount { get; set; }

        /// <summary>
        /// <para>The MoM data for the total number of tables.</para>
        /// </summary>
        [NameInMap("tableCount")]
        [Validation(Required=false)]
        public MoMValues TableCount { get; set; }

        /// <summary>
        /// <para>The data access traffic in the current month, in bytes.</para>
        /// </summary>
        [NameInMap("throughputMonthly")]
        [Validation(Required=false)]
        public long? ThroughputMonthly { get; set; }

        /// <summary>
        /// <para>The MoM data for the total number of files.</para>
        /// </summary>
        [NameInMap("totalFileCount")]
        [Validation(Required=false)]
        public MoMValues TotalFileCount { get; set; }

        /// <summary>
        /// <para>The MoM data for the storage capacity, in bytes.</para>
        /// </summary>
        [NameInMap("totalFileSizeInBytes")]
        [Validation(Required=false)]
        public MoMValues TotalFileSizeInBytes { get; set; }

        [NameInMap("totalMetaFileCount")]
        [Validation(Required=false)]
        public MoMValues TotalMetaFileCount { get; set; }

        [NameInMap("totalMetaSizeInBytes")]
        [Validation(Required=false)]
        public MoMValues TotalMetaSizeInBytes { get; set; }

    }

}
