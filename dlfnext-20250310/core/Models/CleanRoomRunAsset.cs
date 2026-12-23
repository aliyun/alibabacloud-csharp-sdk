// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomRunAsset : TeaModel {
        /// <summary>
        /// <para>运行启动时冻结的资产可见范围版本号。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("assetVersion")]
        [Validation(Required=false)]
        public int? AssetVersion { get; set; }

        /// <summary>
        /// <para>资产引用名称，格式为 &lt;参与方别名&gt;.&lt;资产别名&gt;。</para>
        /// 
        /// <b>Example:</b>
        /// <para>partner_a.users</para>
        /// </summary>
        [NameInMap("ref")]
        [Validation(Required=false)]
        public string Ref { get; set; }

        /// <summary>
        /// <para>运行启动时冻结的源托管 Paimon 表快照 ID，确保整次运行读取一致的数据视图。</para>
        /// 
        /// <b>Example:</b>
        /// <para>42</para>
        /// </summary>
        [NameInMap("snapshotId")]
        [Validation(Required=false)]
        public long? SnapshotId { get; set; }

    }

}
