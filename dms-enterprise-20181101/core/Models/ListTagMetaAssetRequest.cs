// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ListTagMetaAssetRequest : TeaModel {
        /// <summary>
        /// <para>The parent MetaId of the asset.</para>
        /// <list type="bullet">
        /// <item><description>To retrieve the database list on the left side of the DataAgent data center, you do not need to specify this parameter.</description></item>
        /// <item><description>To retrieve the table list of a specific database, set this parameter to the corresponding dbId.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("MetaParentId")]
        [Validation(Required=false)]
        public string MetaParentId { get; set; }

        /// <summary>
        /// <para>The metadata type.</para>
        /// <list type="bullet">
        /// <item><description>To retrieve the database list, set this parameter to META_DATABASE.</description></item>
        /// <item><description>To retrieve the table list of a specific database, set this parameter to META_TABLE.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>META_DATABASE</para>
        /// </summary>
        [NameInMap("MetaType")]
        [Validation(Required=false)]
        public string MetaType { get; set; }

        /// <summary>
        /// <para>The page number.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The search keyword. Fuzzy search is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("SearchKey")]
        [Validation(Required=false)]
        public string SearchKey { get; set; }

        /// <summary>
        /// <para>The tag name. To retrieve the database and table information in a DataAgent workspace, pass the value in the following format: <c>sys::DMS-DA::${DataAgentRegionId}::space:${DataAgentWorkspaceId}</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sys::DMS-DA::cn-hangzhou::space:abcde</para>
        /// </summary>
        [NameInMap("TagName")]
        [Validation(Required=false)]
        public string TagName { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>You can obtain the tenant ID by hovering over the profile picture in the upper-right corner of the system. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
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
