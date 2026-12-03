// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeAttackAnalysisDataRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to perform Base64 encoding on <b>client_url</b> in the query results. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: yes</description></item>
        /// <item><description><b>false</b>: no</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Base64")]
        [Validation(Required=false)]
        public string Base64 { get; set; }

        /// <summary>
        /// <para>The number of the page to return. Pages start from <b>1</b>.</para>
        /// <remarks>
        /// <para>If you set Type to <b>DETAILS</b>, this parameter is required.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The filter conditions for attack events.</para>
        /// <remarks>
        /// <para>Description of the crack_type field:</para>
        /// <list type="bullet">
        /// <item><description>3: MySQL brute-force attacks</description></item>
        /// <item><description>4: FTP brute-force attacks</description></item>
        /// <item><description>5: SSH brute-force attacks</description></item>
        /// <item><description>6: RDP brute-force attacks</description></item>
        /// <item><description>9: SQL Server brute-force attacks</description></item>
        /// <item><description>101: Java Struts2 attack interception</description></item>
        /// <item><description>102: Redis attack interception</description></item>
        /// <item><description>103: AntSword WebShell communication</description></item>
        /// <item><description>104: China Chopper WebShell communication</description></item>
        /// <item><description>133: XISE WebShell communication</description></item>
        /// <item><description>sqli: SQL injection</description></item>
        /// <item><description>codei: code execution</description></item>
        /// <item><description>xss: XSS attack</description></item>
        /// <item><description>lfi: local file inclusion (LFI)</description></item>
        /// <item><description>rfi: remote file inclusion (RFI)</description></item>
        /// <item><description>webshell: web shell</description></item>
        /// <item><description>upload: upload vulnerability</description></item>
        /// <item><description>path: directory traversal</description></item>
        /// <item><description>bypass: unauthorized access</description></item>
        /// <item><description>csrf: CSRF</description></item>
        /// <item><description>crlf: CRLF</description></item>
        /// <item><description>other: other</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;crack_type&quot;:&quot;9&quot;}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public string Data { get; set; }

        /// <summary>
        /// <para>The timestamp when the attack ended. Unit: seconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1649040221</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The language of the request and response messages. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>Settings for the paged query: the number of attack events to return on each paging page.</para>
        /// <remarks>
        /// <para>If you set Type to <b>DETAILS</b>, this parameter is required.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The timestamp when the attack started. By default, the data of the last 7 days is queried. Unit: seconds.</para>
        /// <remarks>
        /// <para>The start time can only be within the last 40 days.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1644027670</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The details of the attack analysis. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>TOTAL</b>: the number of attacks</description></item>
        /// <item><description><b>TREND</b>: the attack trend</description></item>
        /// <item><description><b>PIE_CHART</b>: Attack Type Distribution</description></item>
        /// <item><description><b>SOURCE_TOP</b>: the top 5 attack sources</description></item>
        /// <item><description><b>CLIENT_TOP</b>: the top 5 attacked assets</description></item>
        /// <item><description><b>DETAILS</b>: the list of attack details</description></item>
        /// </list>
        /// <remarks>
        /// <para>If you set Type to <b>DETAILS</b>, the paging parameters are required.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DETAILS</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
