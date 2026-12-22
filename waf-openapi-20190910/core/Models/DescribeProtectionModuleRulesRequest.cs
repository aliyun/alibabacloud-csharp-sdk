// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeProtectionModuleRulesRequest : TeaModel {
        /// <summary>
        /// <para>The type of the protection feature configuration to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>waf-codec</b>: queries the decoding settings of the rule DPI engine.</para>
        /// </description></item>
        /// <item><description><para><b>tamperproof</b>: queries the website tamper-proofing rule configurations.</para>
        /// </description></item>
        /// <item><description><para><b>dlp</b>: queries the sensitive information leakage prevention rule configurations.</para>
        /// </description></item>
        /// <item><description><para><b>ng_account</b>: queries the account security rule configurations.</para>
        /// </description></item>
        /// <item><description><para><b>bot_crawler</b>: queries the allowed crawler rule configurations.</para>
        /// </description></item>
        /// <item><description><para><b>bot_intelligence</b>: queries the bot threat intelligence rule configurations.</para>
        /// </description></item>
        /// <item><description><para><b>antifraud</b>: queries the data risk control protection request configurations.</para>
        /// </description></item>
        /// <item><description><para><b>antifraud_js</b>: queries the data risk control JavaScript insertion page configurations.</para>
        /// </description></item>
        /// <item><description><para><b>bot_algorithm</b>: queries the intelligent algorithm rule configurations.</para>
        /// </description></item>
        /// <item><description><para><b>bot_wxbb_pkg</b>: queries the version protection rules for app protection.</para>
        /// </description></item>
        /// <item><description><para><b>bot_wxbb</b>: queries the path protection rules for app protection.</para>
        /// </description></item>
        /// <item><description><para><b>ac_blacklist</b>: queries the IP blacklist rule configurations.</para>
        /// </description></item>
        /// <item><description><para><b>ac_highfreq</b>: queries the automatic IP address blocking rule configurations for high-frequency web attacks.</para>
        /// </description></item>
        /// <item><description><para><b>ac_dirscan</b>: queries the folder scan protection rule configurations.</para>
        /// </description></item>
        /// <item><description><para><b>ac_custom</b>: queries the custom protection policy rule configurations.</para>
        /// </description></item>
        /// <item><description><para><b>whitelist</b>: queries the whitelist rule configurations.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ac_highfreq</para>
        /// </summary>
        [NameInMap("DefenseType")]
        [Validation(Required=false)]
        public string DefenseType { get; set; }

        /// <summary>
        /// <para>The domain name to query. Details:</para>
        /// <list type="bullet">
        /// <item><description><para>If the <b>DefenseType</b> setting is a value other than <b>ng_account</b> (which means you are querying website protection settings other than account security rules), you must specify this parameter.</para>
        /// <remarks>
        /// <para>You can invoke <a href="https://help.aliyun.com/document_detail/255880.html">DescribeDomainList</a> to query all domain names that are added to WAF.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description><para>If the <b>DefenseType</b> setting is <b>ng_account</b> (which means you are querying account security rules), do not specify this parameter. Otherwise, an error message is returned.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyundoc.com">www.aliyundoc.com</a></para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The ID of the WAF instance.</para>
        /// <remarks>
        /// <para>You can call <a href="https://help.aliyun.com/document_detail/140857.html">DescribeInstanceInfo</a> to query the ID of the current WAF instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf_elasticity-cn-0xldbqt****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The language of the rule name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// <item><description><b>ja</b>: Japanese.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The page number of the current page during paging. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of rules to return on each page during paging. Default value: <b>10</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The settings for the filtering and sorting of rules, expressed as a JSON format string. The JSON string contains the following parameters:</para>
        /// <remarks>
        /// <para>This parameter must use the Base64 encoding format. Construct a JSON format string based on the following parameter description and then transform it into the Base64 encoding format.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><para><b>filter</b>: JSON format string | Optional | The filter conditions, described as a JSON string format that contains the following parameters:</para>
        /// <list type="bullet">
        /// <item><description><para><b>nameId</b>: String | Optional | Queries rules whose rule ID is equal to this value or whose rule name contains this value.</para>
        /// </description></item>
        /// <item><description><para><b>scene</b>: String | Optional | The settings for the protection module to query. The valid values are the same as those of the <b>DefenseType</b> parameter.</para>
        /// </description></item>
        /// <item><description><para><b>enabled</b>: Boolean | Optional | The settings for the rule status to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>false</b>: disabled.</para>
        /// </description></item>
        /// <item><description><para><b>true</b>: enabled.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para><b>status</b>: Integer | Optional | The settings for the rule status to query. This parameter has the same meaning as the <b>enabled</b> parameter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>0</b>: disabled.</para>
        /// </description></item>
        /// <item><description><para><b>1</b>: enabled.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para><b>ruleId</b>: Integer | Optional | The settings for the rule ID to query.</para>
        /// </description></item>
        /// <item><description><para><b>ruleIdList</b>: Array | Optional | The settings for the list of rule IDs to query. Separate multiple rule IDs with commas (,).</para>
        /// </description></item>
        /// <item><description><para><b>sceneList</b>: Array | Optional | The settings for the list of protection modules to query. The valid values are the same as those of the <b>DefenseType</b> parameter. Separate multiple protection modules with commas (,).</para>
        /// </description></item>
        /// <item><description><para><b>originList</b>: Array | Optional | The settings for the rule sources. Valid values: <b>system</b> (automatically generated by the system) and <b>custom</b> (manually created). Separate multiple sources with commas (,).</para>
        /// </description></item>
        /// <item><description><para><b>tag</b>: String | Optional | If the settings for the protection module to query is the Protection whitelist (<b>whitelist</b>), you can use this parameter to query whitelist rules that skip detection for a specified module. For the valid values and meanings of the <b>tag</b> parameter, see the description of whitelist rule configurations in the response parameters.</para>
        /// </description></item>
        /// <item><description><para><b>origin</b>: String | Optional | If the settings for the protection module to query is the Protection whitelist (<b>whitelist</b>), you can use this parameter to query whitelist rules automatically added by the WAF intelligent rule hosting feature. Set the value to <b>ai</b>. If you do not set this parameter, all whitelist rules are queried, including manually added rules and rules automatically added by the intelligent rule hosting feature.</para>
        /// </description></item>
        /// <item><description><para><b>category</b>: String | Optional | If the settings for the protection module to query is the Protection whitelist (<b>whitelist</b>), you can use this parameter to query a specified whitelist categorization. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>waf</b>: website whitelist.</para>
        /// </description></item>
        /// <item><description><para><b>ws</b>: web intrusion prevention whitelist.</para>
        /// </description></item>
        /// <item><description><para><b>ac</b>: access control or throttling whitelist.</para>
        /// </description></item>
        /// <item><description><para><b>ds</b>: data security whitelist.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para><b>orderBy</b>: String | Optional | The sorting field. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>action</b>: the action of the rule. This value is valid only when you query custom protection policy rules.</para>
        /// </description></item>
        /// <item><description><para><b>gmt_modified</b>: the last modification time. This is the default value.</para>
        /// </description></item>
        /// <item><description><para><b>name</b>: the rule name.</para>
        /// </description></item>
        /// <item><description><para><b>status</b>: the rule status.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para><b>desc</b>: Boolean | Optional | Specifies whether to sort the rules in descending order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>false</b>: sorts the rules in ascending order.</para>
        /// </description></item>
        /// <item><description><para><b>true</b>: sorts the rules in descending order. This is the default value.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>e2ZpbHRlcjp7InJ1bGVJZCI6NDI3NTV9LG9yZGVyQnk6ImdtdF9tb2RpZmllZCIsZGVzYzp0cnVlfQ==</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>The region where the WAF instance resides. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>cn-hangzhou</b>: the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>ap-southeast-1</b>: outside the Chinese mainland.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the WAF instance belongs in Resource Management.</para>
        /// <para>If you do not specify this parameter, the default resource group is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfm2pz25js****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

    }

}
