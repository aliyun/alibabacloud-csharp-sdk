// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomRunAsset : TeaModel {
        /// <summary>
        /// <para>The asset version frozen at runtime.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("assetVersion")]
        [Validation(Required=false)]
        public int? AssetVersion { get; set; }

        /// <summary>
        /// <para>The asset referenced at runtime, in the format of <participant alias>.<asset alias>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>owner.trips</para>
        /// </summary>
        [NameInMap("ref")]
        [Validation(Required=false)]
        public string Ref { get; set; }

        /// <summary>
        /// <para>The Paimon snapshot ID frozen at runtime.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("snapshotId")]
        [Validation(Required=false)]
        public long? SnapshotId { get; set; }

    }

}
