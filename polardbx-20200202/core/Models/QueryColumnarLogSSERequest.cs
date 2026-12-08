// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardbx20200202.Models
{
    public class QueryColumnarLogSSERequest : TeaModel {
        /// <summary>
        /// <para>The ID of the PolarDB-X instance for which you want to query the column store audit logs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pxc-********</para>
        /// </summary>
        [NameInMap("DBInstanceName")]
        [Validation(Required=false)]
        public string DBInstanceName { get; set; }

        /// <summary>
        /// <para>The maximum number of result rows to return for this request. Valid values: 1 to 10000. If this parameter is not specified, the SQL statement submitted by the caller is not additionally restricted, but it is still subject to the server-side Server-Sent Events (SSE) limit of 10,000 rows and the top-level LIMIT clause in the SQL statement.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("MaxResultRows")]
        [Validation(Required=false)]
        public long? MaxResultRows { get; set; }

        /// <summary>
        /// <para>The region ID. It must be the same as the region where the SQLQuery service is deployed.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The read-only query statement to be executed. Only a single MySQL SELECT statement is supported. The queried table must be fully qualified in the polardbx_sls.<table_name> format. Only the following tables are supported: polardbx_sls.polardbx_log (kernel logs), polardbx_sls.slow_detail_log (slow query logs), polardbx_sls.slow_trans_log (slow transaction logs), and polardbx_sls.sql_audit_log (audit logs). Multi-statements, write operations, locks, user variables, dynamic placeholders, and reserved hints are not supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT * FROM polardbx_sls.sql_audit_log LIMIT 100</para>
        /// </summary>
        [NameInMap("SQL")]
        [Validation(Required=false)]
        public string SQL { get; set; }

    }

}
