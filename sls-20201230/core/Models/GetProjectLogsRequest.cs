// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetProjectLogsRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to use Dedicated SQL. For more information, see <a href="https://help.aliyun.com/document_detail/223777.html">Enable Dedicated SQL</a>.</para>
        /// <list type="bullet">
        /// <item><description>true: Dedicated SQL is used.</description></item>
        /// <item><description>false (default): Standard SQL is used.</description></item>
        /// </list>
        /// <para>In addition to configuring Dedicated SQL by using the powerSql parameter settings, you can also use the <b>query</b> parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("powerSql")]
        [Validation(Required=false)]
        public bool? PowerSql { get; set; }

        /// <summary>
        /// <para>The standard SQL statement. For example, if the Logstore is named nginx-moni, you can query the number of visits between 2022-03-01 10:41:40 and 2022-03-01 10:56:40.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT COUNT(*) as pv FROM nginx-moni where <b>time</b> &gt; 1646102500 and <b>time</b> &lt; 1646103400</para>
        /// </summary>
        [NameInMap("query")]
        [Validation(Required=false)]
        public string Query { get; set; }

    }

}
