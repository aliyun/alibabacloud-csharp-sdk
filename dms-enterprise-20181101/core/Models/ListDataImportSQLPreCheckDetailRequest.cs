// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ListDataImportSQLPreCheckDetailRequest : TeaModel {
        /// <summary>
        /// <para>The ticket ID. You can call the <a href="https://help.aliyun.com/document_detail/144643.html">ListOrders</a> operation to obtain the value of this parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11****</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public long? OrderId { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumer")]
        [Validation(Required=false)]
        public long? PageNumer { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The SQL type. Valid values for common SQL types:</para>
        /// <list type="bullet">
        /// <item><description><b>SELECT</b>: query</description></item>
        /// <item><description><b>INSERT</b>: insert</description></item>
        /// <item><description><b>DELETE</b>: delete</description></item>
        /// <item><description><b>CREATE_TABLE</b>: create table</description></item>
        /// </list>
        /// <remarks>
        /// <para>You can choose <b>Security and Specifications</b> &gt; <b>Operation Audit</b> in the top navigation bar to view more SQL types.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>INSERT</para>
        /// </summary>
        [NameInMap("SqlType")]
        [Validation(Required=false)]
        public string SqlType { get; set; }

        /// <summary>
        /// <para>The ticket status. If you do not specify this parameter, all statuses are selected by default. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>INIT</b>: Initialized.</description></item>
        /// <item><description><b>RUNNING</b>: Running.</description></item>
        /// <item><description><b>SUCCESS</b>: Completed.</description></item>
        /// <item><description><b>TIMEOUT</b>: Timed out and skipped.</description></item>
        /// <item><description><b>FAIL</b>: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("StatusCode")]
        [Validation(Required=false)]
        public string StatusCode { get; set; }

        /// <summary>
        /// <para>The tenant ID. You can call the <a href="https://help.aliyun.com/document_detail/198073.html">GetUserActiveTenant</a> or <a href="https://help.aliyun.com/document_detail/198074.html">ListUserTenants</a> operation to obtain the value of this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
