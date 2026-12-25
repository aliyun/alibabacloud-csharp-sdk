// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ListOrdersRequest : TeaModel {
        /// <summary>
        /// <para>The end time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-04-09 11:00:00</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The search type. If you do not specify this parameter, the system queries the tickets that you initiated (AS_COMMITTER) by default. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>AS_ADMIN</b>: The ticket dashboard. This value requires the administrator role.</description></item>
        /// <item><description><b>AS_COMMITTER</b>: the tickets that you initiated</description></item>
        /// <item><description><b>AS_HANDLER</b>: the tickets pending your processing</description></item>
        /// <item><description><b>AS_OWNER</b>: the tickets that you have processed</description></item>
        /// <item><description><b>AS_Related</b>: the tickets related to you<remarks>
        /// <list type="bullet">
        /// <item><description>Set this parameter to AS_ADMIN.</description></item>
        /// </list>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>AS_COMMITTER</para>
        /// </summary>
        [NameInMap("OrderResultType")]
        [Validation(Required=false)]
        public string OrderResultType { get; set; }

        /// <summary>
        /// <para>The ticket status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ALL</b>: all statuses</description></item>
        /// <item><description><b>FINISHED</b>: finished</description></item>
        /// <item><description><b>RUNNING</b>: running</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ALL</para>
        /// </summary>
        [NameInMap("OrderStatus")]
        [Validation(Required=false)]
        public string OrderStatus { get; set; }

        /// <summary>
        /// <para>The starting page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ticket type. For valid values, see <a href="https://help.aliyun.com/document_detail/429109.html">PluginType parameter description</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DC_COMMON</para>
        /// </summary>
        [NameInMap("PluginType")]
        [Validation(Required=false)]
        public string PluginType { get; set; }

        /// <summary>
        /// <para>The search content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("SearchContent")]
        [Validation(Required=false)]
        public string SearchContent { get; set; }

        /// <summary>
        /// <para>The time search condition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>CREATE_TIME</b>: the creation time</description></item>
        /// <item><description><b>MODIFY_TIME</b>: the modification time</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CREATE_TIME</para>
        /// </summary>
        [NameInMap("SearchDateType")]
        [Validation(Required=false)]
        public string SearchDateType { get; set; }

        /// <summary>
        /// <para>The start time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-04-08 11:00:00</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The tenant ID. You can call the <a href="https://help.aliyun.com/document_detail/198073.html">GetUserActiveTenant</a> or <a href="https://help.aliyun.com/document_detail/198074.html">ListUserTenants</a> operation to obtain the value of this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
