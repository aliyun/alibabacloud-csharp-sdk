// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribePropertyScaDetailRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the type of asset fingerprint to query. Default value: <b>sca</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>sca</b>: Middleware.</description></item>
        /// <item><description><b>sca_database</b>: Database.</description></item>
        /// <item><description><b>sca_web</b>: Web service.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If you do not specify this parameter, the default value <b>sca</b> is used, which indicates that middleware asset fingerprints are queried.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>sca</para>
        /// </summary>
        [NameInMap("Biz")]
        [Validation(Required=false)]
        public string Biz { get; set; }

        /// <summary>
        /// <para>Specifies the type of the middleware, database, or web service to query. Valid values:  </para>
        /// <list type="bullet">
        /// <item><description><b>system_service</b>: System service.</description></item>
        /// <item><description><b>software_library</b>: Software library.</description></item>
        /// <item><description><b>docker_component</b>: Docker component.</description></item>
        /// <item><description><b>database</b>: Database.</description></item>
        /// <item><description><b>web_container</b>: Web container.</description></item>
        /// <item><description><b>jar</b>: JAR package.</description></item>
        /// <item><description><b>web_framework</b>: Web framework.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>system_service</para>
        /// </summary>
        [NameInMap("BizType")]
        [Validation(Required=false)]
        public string BizType { get; set; }

        /// <summary>
        /// <para>Specifies the page number of the returned results to display. Default value: <b>1</b>, which indicates that the first page is displayed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>Specifies the language type for requests and responses. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The name of the middleware, database, or web service.</para>
        /// <remarks>
        /// <para>This parameter is deprecated. Ignore this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        [Obsolete]
        public long? Name { get; set; }

        /// <summary>
        /// <para>The token that marks the position from which to start reading. If you leave this parameter empty, the reading starts from the beginning.</para>
        /// <remarks>
        /// <para>You do not need to specify this parameter for the first call. The response to the first call includes the NextToken for the second call. The response to each subsequent call includes the NextToken for the next call.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAV3MpHK1AP0pfERHZN5pu6k+AtdhNE3kgQEK36GujZ5on+tWdc+4WoaoMP/kUNxxxx</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The number of asset fingerprint entries to return on each page in a paging query. Default value: <b>10</b>, which indicates that 10 asset fingerprint entries are returned on each page.</para>
        /// <remarks>
        /// <para>Do not leave PageSize empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The process ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>756</para>
        /// </summary>
        [NameInMap("Pid")]
        [Validation(Required=false)]
        public string Pid { get; set; }

        /// <summary>
        /// <para>The listening port of the process.</para>
        /// 
        /// <b>Example:</b>
        /// <para>68</para>
        /// </summary>
        [NameInMap("Port")]
        [Validation(Required=false)]
        public string Port { get; set; }

        /// <summary>
        /// <para>The end time of the timestamp query for process startup, in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1641110965</para>
        /// </summary>
        [NameInMap("ProcessStartedEnd")]
        [Validation(Required=false)]
        public long? ProcessStartedEnd { get; set; }

        /// <summary>
        /// <para>The start time of the timestamp query for process startup, in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1641024565</para>
        /// </summary>
        [NameInMap("ProcessStartedStart")]
        [Validation(Required=false)]
        public long? ProcessStartedStart { get; set; }

        /// <summary>
        /// <para>The search condition, which is the server name or IP address.</para>
        /// <remarks>
        /// <para>Fuzzy search is supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>192.168</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud account of the member accounts in the resource folder.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The name of the asset fingerprint to query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>openssl</para>
        /// </summary>
        [NameInMap("ScaName")]
        [Validation(Required=false)]
        public string ScaName { get; set; }

        /// <summary>
        /// <para>The process name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>open</para>
        /// </summary>
        [NameInMap("ScaNamePattern")]
        [Validation(Required=false)]
        public string ScaNamePattern { get; set; }

        /// <summary>
        /// <para>The version of the middleware, database, or web service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.0.2k</para>
        /// </summary>
        [NameInMap("ScaVersion")]
        [Validation(Required=false)]
        public string ScaVersion { get; set; }

        /// <summary>
        /// <para>The search condition list.</para>
        /// </summary>
        [NameInMap("SearchCriteriaList")]
        [Validation(Required=false)]
        public List<DescribePropertyScaDetailRequestSearchCriteriaList> SearchCriteriaList { get; set; }
        public class DescribePropertyScaDetailRequestSearchCriteriaList : TeaModel {
            /// <summary>
            /// <para>The name of the search condition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Name</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The filter value of the search condition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>Specifies the content to query. You must enter different query content based on the value of <b>SearchItem</b>:</para>
        /// <list type="bullet">
        /// <item><description>If <b>SearchItem</b> is set to <b>name</b>, you must enter the name of the asset fingerprint.</description></item>
        /// <item><description>If <b>SearchItem</b> is set to <b>type</b>, you must select the type of the asset fingerprint to query. Valid values:   <list type="bullet">
        /// <item><description><b>system_service</b>: System service.</description></item>
        /// <item><description><b>software_library</b>: Software library.</description></item>
        /// <item><description><b>docker_component</b>: Docker component.</description></item>
        /// <item><description><b>database</b>: Database.</description></item>
        /// <item><description><b>web_container</b>: Web container.</description></item>
        /// <item><description><b>jar</b>: JAR package.</description></item>
        /// <item><description><b>web_framework</b>: Web framework.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>You must use <b>SearchItem</b> and <b>SearchInfo</b> together. By specifying both parameters (specifying only one is invalid), you can view all data of asset fingerprints with a specific name or type.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>openssl</para>
        /// </summary>
        [NameInMap("SearchInfo")]
        [Validation(Required=false)]
        public string SearchInfo { get; set; }

        /// <summary>
        /// <para>Specifies the content of the sub-search condition. You must enter different query content based on the value of <b>SearchItemSub</b>:</para>
        /// <list type="bullet">
        /// <item><description>If <b>SearchItemSub</b> is set to <b>port</b>, you must enter the port.</description></item>
        /// <item><description>If <b>SearchItemSub</b> is set to <b>pid</b>, you must enter the process ID.</description></item>
        /// <item><description>If <b>SearchItemSub</b> is set to <b>version</b>, you must enter the version of the middleware, database, or web service.</description></item>
        /// <item><description>If <b>SearchItemSub</b> is set to <b>user</b>, you must enter the username.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Sub-search conditions help you search for specific data lists of middleware, databases, or web services.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1.0.2k</para>
        /// </summary>
        [NameInMap("SearchInfoSub")]
        [Validation(Required=false)]
        public string SearchInfoSub { get; set; }

        /// <summary>
        /// <para>Specifies the type of the search condition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>name</b>: The name of the middleware, database, or web service.</description></item>
        /// <item><description><b>type</b>: The type of the middleware, database, or web service.</description></item>
        /// </list>
        /// <remarks>
        /// <para>You must use <b>SearchItem</b> and <b>SearchInfo</b> together. By specifying both parameters (specifying only one is invalid), you can view all data of asset fingerprints with a specific name or type.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>name</para>
        /// </summary>
        [NameInMap("SearchItem")]
        [Validation(Required=false)]
        public string SearchItem { get; set; }

        /// <summary>
        /// <para>Specifies the type of the sub-search condition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>port</b>: Port.</description></item>
        /// <item><description><b>pid</b>: Process ID.</description></item>
        /// <item><description><b>version</b>: Version.</description></item>
        /// <item><description><b>user</b>: User.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>version</para>
        /// </summary>
        [NameInMap("SearchItemSub")]
        [Validation(Required=false)]
        public string SearchItemSub { get; set; }

        /// <summary>
        /// <para>Specifies whether to use the NextToken method to pull asset list data. If you use this parameter, TotalCount is not returned. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Use the NextToken method.</description></item>
        /// <item><description><b>false</b>: Do not use the NextToken method.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("UseNextToken")]
        [Validation(Required=false)]
        public bool? UseNextToken { get; set; }

        /// <summary>
        /// <para>The user that runs the process.</para>
        /// 
        /// <b>Example:</b>
        /// <para>root</para>
        /// </summary>
        [NameInMap("User")]
        [Validation(Required=false)]
        public string User { get; set; }

        /// <summary>
        /// <para>The UUID of the server where the middleware, database, or web service resides.</para>
        /// 
        /// <b>Example:</b>
        /// <para>uuid-02ebabe7-1c19-ab****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
