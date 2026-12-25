// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class SetOwnersRequest : TeaModel {
        /// <summary>
        /// <para>The user IDs of the owners. Separate multiple user IDs with commas (,). You can call the <a href="https://help.aliyun.com/document_detail/147098.html">GetUser</a> or <a href="https://help.aliyun.com/document_detail/141938.html">ListUsers</a> operation to obtain the value of UserId.</para>
        /// <remarks>
        /// <para>The parameter name for the user ID is UserId.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>51****</para>
        /// </summary>
        [NameInMap("OwnerIds")]
        [Validation(Required=false)]
        public string OwnerIds { get; set; }

        /// <summary>
        /// <para>The owner type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>INSTANCE: the owner of an instance.</description></item>
        /// <item><description>DATABASE: the owner of a physical database.</description></item>
        /// <item><description>LOGIC_DATABASE: the owner of a logical database.</description></item>
        /// <item><description>TABLE: the owner of a physical table.</description></item>
        /// <item><description>LOGIC_TABLE: the owner of a logical table.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INSTANCE</para>
        /// </summary>
        [NameInMap("OwnerType")]
        [Validation(Required=false)]
        public string OwnerType { get; set; }

        /// <summary>
        /// <para>The resource ID. The resource ID varies based on the owner type. The mappings between owner types and resource IDs are as follows:</para>
        /// <list type="bullet">
        /// <item><description>INSTANCE: the InstanceId of the instance. You can call the <a href="https://help.aliyun.com/document_detail/141936.html">ListInstances</a> operation to obtain the value of this parameter.</description></item>
        /// <item><description>DATABASE: the DatabaseId of the physical database. You can call the <a href="https://help.aliyun.com/document_detail/141873.html">ListDatabases</a> operation to obtain the value of this parameter.</description></item>
        /// <item><description>LOGIC_DATABASE: the DatabaseId of the logical database. You can call the <a href="https://help.aliyun.com/document_detail/141874.html">ListLogicDatabases</a> operation to obtain the value of this parameter.</description></item>
        /// <item><description>TABLE: the TableId of the physical table. You can call the <a href="https://help.aliyun.com/document_detail/141878.html">ListTables</a> operation to obtain the value of this parameter.</description></item>
        /// <item><description>LOGIC_TABLE: the TableId of the logical table. You can call the <a href="https://help.aliyun.com/document_detail/141875.html">ListLogicTables</a> operation to obtain the value of this parameter.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>174****</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public string ResourceId { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>Move the pointer over the profile picture in the upper-right corner of the page to view the tenant ID. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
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
