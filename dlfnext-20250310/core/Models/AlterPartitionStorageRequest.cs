// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class AlterPartitionStorageRequest : TeaModel {
        /// <summary>
        /// <para>The name of the target partition. This parameter is required. Concatenate the partition keys in the order of the table partition keys in the key=value format, and separate multi-level partitions with a forward slash (/).</para>
        /// 
        /// <b>Example:</b>
        /// <para>dt=2026-12-01/hr=10</para>
        /// </summary>
        [NameInMap("partitionName")]
        [Validation(Required=false)]
        public string PartitionName { get; set; }

        /// <summary>
        /// <para>The storage action to be executed. This parameter is required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>TO_RESTORE: Restores an archive or cold archive partition.</description></item>
        /// <item><description>TO_STANDARD: Transitions the partition to standard storage.</description></item>
        /// <item><description>TO_IA: Transitions the partition to Infrequent Access storage.</description></item>
        /// <item><description>TO_ARCHIVE: Transitions the partition to archive storage.</description></item>
        /// <item><description>TO_COLD_ARCHIVE: Transitions the partition to cold archive storage.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>TO_RESTORE</para>
        /// </summary>
        [NameInMap("storageAction")]
        [Validation(Required=false)]
        public string StorageAction { get; set; }

        /// <summary>
        /// <para>The extended parameters for the storage action in key-value pairs. Only when storageAction is set to TO_RESTORE, you can optionally pass the key storage-lifecycle.restore-state.duration-day to specify the restore duration in days. Archive storage supports 1 to 7 days, and cold archive storage supports 1 to 365 days. The default value is 1 if this parameter is not specified. Do not pass this parameter when executing other storage class transition actions.</para>
        /// </summary>
        [NameInMap("storageActionParams")]
        [Validation(Required=false)]
        public Dictionary<string, string> StorageActionParams { get; set; }

        /// <summary>
        /// <para>A reserved field. Do not pass an actual storage class enumeration when calling this operation. Leave it empty or pass NONE. Specify the target operation uniformly through storageAction.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NONE</para>
        /// </summary>
        [NameInMap("storageClass")]
        [Validation(Required=false)]
        public string StorageClass { get; set; }

    }

}
