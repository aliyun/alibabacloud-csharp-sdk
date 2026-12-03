// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeAttackAnalysisDataResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of attack events. This parameter contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>client_url</b>: the URL of the attack request</description></item>
        /// <item><description><b>internetIp</b>: the IP address of the asset instance</description></item>
        /// <item><description><b>instanceName</b>: the name of the asset instance</description></item>
        /// <item><description><b>table_src</b>: the data source</description></item>
        /// <item><description><b>uuid</b>: the UUID of the asset instance</description></item>
        /// <item><description><b>crack_method</b>: the attack request method</description></item>
        /// <item><description><b>crack_hour</b>: the attack time</description></item>
        /// <item><description><b>crack_src_ip</b>: the IP address of the attacker</description></item>
        /// <item><description><b>instanceId</b>: the instance ID</description></item>
        /// <item><description><b>dst_port</b>: the attacked port</description></item>
        /// <item><description><b>client_ip</b>: the attacked IP address</description></item>
        /// <item><description><b>location</b>: the region of the attacker</description></item>
        /// <item><description><b>aliuid</b>: the Alibaba Cloud account ID</description></item>
        /// <item><description><b>crack_cnt</b>: the number of attacks</description></item>
        /// <item><description><b>crack_type</b>: the attack type. Valid values:<list type="bullet">
        /// <item><description><b>113</b>: improper permissions</description></item>
        /// <item><description><b>112</b>: redirect attack</description></item>
        /// <item><description><b>upload</b>: upload vulnerability</description></item>
        /// <item><description><b>other</b>: other</description></item>
        /// <item><description><b>webshell</b>: web shell</description></item>
        /// <item><description><b>201</b>: abnormal connection attack</description></item>
        /// <item><description><b>9</b>: SQL Server brute-force attacks</description></item>
        /// <item><description><b>5</b>: SSH brute-force attacks</description></item>
        /// <item><description><b>6</b>: RDP brute-force attacks</description></item>
        /// <item><description><b>lfi</b>: local file inclusion (LFI)</description></item>
        /// <item><description><b>7</b>: code execution attack</description></item>
        /// <item><description><b>sqli</b>: SQL injection</description></item>
        /// <item><description><b>209</b>: web attack</description></item>
        /// <item><description><b>31</b>: buffer overflow attack</description></item>
        /// <item><description><b>3</b>: MySQL brute-force attacks</description></item>
        /// <item><description><b>30</b>: clickjacking</description></item>
        /// <item><description><b>4</b>: FTP brute-force attacks</description></item>
        /// <item><description><b>bypass</b>: unauthorized access</description></item>
        /// <item><description><b>33</b>: format character string</description></item>
        /// <item><description><b>deeplearning</b>: other</description></item>
        /// <item><description><b>32</b>: integer overflow attack</description></item>
        /// <item><description><b>203</b>: brute-force attacks</description></item>
        /// <item><description><b>34</b>: race condition</description></item>
        /// <item><description><b>rfi</b>: remote file inclusion (RFI)</description></item>
        /// <item><description><b>0</b>: SQL injection attack</description></item>
        /// <item><description><b>212</b>: mining behavior</description></item>
        /// <item><description><b>213</b>: reverse shell attack</description></item>
        /// <item><description><b>211</b>: worms virus request</description></item>
        /// <item><description><b>61</b>: timeout attack</description></item>
        /// <item><description><b>20</b>: directory traversal attack</description></item>
        /// <item><description><b>xss</b>: XSS attack</description></item>
        /// <item><description><b>22</b>: unauthorized access attack</description></item>
        /// <item><description><b>21</b>: scan attack</description></item>
        /// <item><description><b>24</b>: file modification attack</description></item>
        /// <item><description><b>26</b>: file delete attack</description></item>
        /// <item><description><b>25</b>: file read attack</description></item>
        /// <item><description><b>28</b>: CRLF injection attack</description></item>
        /// <item><description><b>27</b>: logic error</description></item>
        /// <item><description><b>29</b>: template injection attack</description></item>
        /// <item><description><b>csrf</b>: CSRF</description></item>
        /// <item><description><b>path</b>: directory traversal</description></item>
        /// <item><description><b>crlf</b>: CRLF</description></item>
        /// <item><description><b>102</b>: cross-site request forgery attack</description></item>
        /// <item><description><b>103</b>: server-side request forgery (SSRF) attack</description></item>
        /// <item><description><b>101</b>: cross-site scripting (XSS) attack</description></item>
        /// <item><description><b>11</b>: file inclusion attack</description></item>
        /// <item><description><b>10</b>: file upload attack</description></item>
        /// <item><description><b>12</b>: upload vulnerability</description></item>
        /// <item><description><b>15</b>: access without authorization</description></item>
        /// <item><description><b>14</b>: information leak attack</description></item>
        /// <item><description><b>17</b>: XML entity injection attack</description></item>
        /// <item><description><b>16</b>: insecure configuration</description></item>
        /// <item><description><b>19</b>: LDAP injection attack</description></item>
        /// <item><description><b>18</b>: XPath injection attack</description></item>
        /// <item><description><b>codei</b>: code execution</description></item>
        /// <item><description><b>ai_webshell</b>: intelligent defense against web shell upload</description></item>
        /// <item><description><b>alinet_webrce</b>: adaptive web attack defense</description></item>
        /// <item><description><b>210</b>: JSP web shell upload</description></item>
        /// <item><description><b>161</b>: web shell upload</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;crack_hour&quot;:1662480000000,&quot;crack_cnt&quot;:471},{&quot;crack_hour&quot;:1662483600000,&quot;crack_cnt&quot;:461},{&quot;crack_hour&quot;:1662487200000,&quot;crack_cnt&quot;:445},{&quot;crack_hour&quot;:1662490800000,&quot;crack_cnt&quot;:471},{&quot;crack_hour&quot;:1662494400000,&quot;crack_cnt&quot;:534},{&quot;crack_hour&quot;:1662498000000,&quot;crack_cnt&quot;:652},{&quot;crack_hour&quot;:1662501600000,&quot;crack_cnt&quot;:706},{&quot;crack_hour&quot;:1662505200000,&quot;crack_cnt&quot;:613},{&quot;crack_hour&quot;:1662508800000,&quot;crack_cnt&quot;:578},{&quot;crack_hour&quot;:1662512400000,&quot;crack_cnt&quot;:577},{&quot;crack_hour&quot;:1662516000000,&quot;crack_cnt&quot;:616},{&quot;crack_hour&quot;:1662519600000,&quot;crack_cnt&quot;:597},{&quot;crack_hour&quot;:1662523200000,&quot;crack_cnt&quot;:575},{&quot;crack_hour&quot;:1662526800000,&quot;crack_cnt&quot;:507}]</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public string Data { get; set; }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Page")]
        [Validation(Required=false)]
        public int? Page { get; set; }

        /// <summary>
        /// <para>The number of attack events returned per page during a paged query. Default value: 10, which indicates that 10 attack events are displayed per paging page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the request. It is a unique identifier generated by Alibaba Cloud for the request and can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4C1AE3F3-18FA-4108-BBB9-AFA1A032756C</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of queried attack events.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
