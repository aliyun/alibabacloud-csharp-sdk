// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class AddLogicTableRouteConfigRequest : TeaModel {
        /// <summary>
        /// <para>The expression of the routing algorithm. You can refer to the DMS documentation to configure the routing algorithm expression. For more information, see <a href="https://help.aliyun.com/document_detail/107594.html">Routing algorithm configuration</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>#id#%16</para>
        /// </summary>
        [NameInMap("RouteExpr")]
        [Validation(Required=false)]
        public string RouteExpr { get; set; }

        /// <summary>
        /// <para>The unique key of the routing algorithm.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can define a custom route algorithm unique key without any format constraints.</description></item>
        /// <item><description>The unique keys of routing algorithm configurations under the same logical table must be unique.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>id-hash-mod16</para>
        /// </summary>
        [NameInMap("RouteKey")]
        [Validation(Required=false)]
        public string RouteKey { get; set; }

        /// <summary>
        /// <para>The ID of the table in the logical database. You can call the <a href="https://help.aliyun.com/document_detail/141875.html">ListLogicTables</a> operation to obtain the value of this parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4****</para>
        /// </summary>
        [NameInMap("TableId")]
        [Validation(Required=false)]
        public long? TableId { get; set; }

        /// <summary>
        /// <para>The tenant ID. You can call the <a href="https://help.aliyun.com/document_detail/198073.html">GetUserActiveTenant</a> operation to obtain the value of this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
