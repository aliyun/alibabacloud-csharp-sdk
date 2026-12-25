// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class TagMetaAssetRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable automatic creation of the label if it does not exist. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enables automatic creation of the label.</description></item>
        /// <item><description>false: Does not enable automatic creation of the label.</description></item>
        /// </list>
        /// <para>Set the value to true in DataAgent scenarios.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("CreateTagIfNotExists")]
        [Validation(Required=false)]
        public bool? CreateTagIfNotExists { get; set; }

        /// <summary>
        /// <para>The list of table assets to which the tag is bound. Specify the list in JSON array format. Each element specifies a table by using MetaId.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("MetaItems")]
        [Validation(Required=false)]
        public List<TagMetaAssetRequestMetaItems> MetaItems { get; set; }
        public class TagMetaAssetRequestMetaItems : TeaModel {
            /// <summary>
            /// <para>The identifier of the table asset. When MetaType is set to META_TABLE, the format is <c>dbId,tableFullName</c>, where dbId is the DMS database ID and tableFullName is the table name. For SQL Server tables, use <c>schema name.table name</c> as the tableFullName.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>67040567,slice_snapshot_intervals_2025_11_03</para>
            /// </summary>
            [NameInMap("MetaId")]
            [Validation(Required=false)]
            public string MetaId { get; set; }

        }

        /// <summary>
        /// <para>The Asset Type to which the label is attached. Set the value to META_TABLE, which indicates a table asset.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>META_TABLE</para>
        /// </summary>
        [NameInMap("MetaType")]
        [Validation(Required=false)]
        public string MetaType { get; set; }

        /// <summary>
        /// <para>The tag name. In DataAgent workspace scenarios, use the following format: <c>sys::DMS-DA::${DataAgentRegionId}::space:${DataAgentWorkspaceId}</c>. DataAgentRegionId is the region ID of DataAgent, and DataAgentWorkspaceId is the workspace ID. Use the same TagName when adding and querying the database and table information of the same workspace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sys::DMS-DA::cn-hangzhou::space:2vv52gg2ooqqea518c2mp4dbq</para>
        /// </summary>
        [NameInMap("TagName")]
        [Validation(Required=false)]
        public string TagName { get; set; }

        /// <summary>
        /// <para>Specifies whether to propagate the tag. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The tag of the table asset is propagated upward to the parent database.</description></item>
        /// <item><description>false: The tag is not propagated.</description></item>
        /// </list>
        /// <para>Set the value to true in DataAgent scenarios so that the parent database can be obtained by querying the database list through ListTagMetaAsset.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("TagSpread")]
        [Validation(Required=false)]
        public bool? TagSpread { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>You can obtain the tenant ID by moving the pointer over the profile picture in the upper-right corner of the console. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
