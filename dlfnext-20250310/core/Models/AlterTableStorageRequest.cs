// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class AlterTableStorageRequest : TeaModel {
        /// <summary>
        /// <para>The storage action to be performed. This parameter is required. Valid values: TO_RESTORE (restores an Archive or Cold Archive table), TO_STANDARD (converts the storage class to Standard), TO_IA (converts the storage class to Infrequent Access), TO_ARCHIVE (converts the storage class to Archive), and TO_COLD_ARCHIVE (converts the storage class to Cold Archive).</para>
        /// 
        /// <b>Example:</b>
        /// <para>TO_RESTORE</para>
        /// </summary>
        [NameInMap("storageAction")]
        [Validation(Required=false)]
        public string StorageAction { get; set; }

        /// <summary>
        /// <para>The extended parameters for the storage action, specified as key-value pairs. This parameter is optional and applies only when storageAction is set to TO_RESTORE. You can specify the key storage-lifecycle.restore-state.duration-day to set the number of days for which the restored state is retained. Valid values: 1 to 7 for Archive storage and 1 to 365 for Cold Archive storage. Default value: 1. Do not specify this parameter when you perform other storage class conversion actions.</para>
        /// </summary>
        [NameInMap("storageActionParams")]
        [Validation(Required=false)]
        public Dictionary<string, string> StorageActionParams { get; set; }

        /// <summary>
        /// <para>A reserved field. Do not specify an actual storage class enum value when you call this operation. Leave this parameter empty or set it to NONE. Specify the target operation by using storageAction.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NONE</para>
        /// </summary>
        [NameInMap("storageClass")]
        [Validation(Required=false)]
        public string StorageClass { get; set; }

    }

}
