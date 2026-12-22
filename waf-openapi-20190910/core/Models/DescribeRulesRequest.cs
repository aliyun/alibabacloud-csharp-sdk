// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeRulesRequest : TeaModel {
        /// <summary>
        /// <para>The application type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: general</description></item>
        /// <item><description><b>1</b>: WordPress</description></item>
        /// <item><description><b>2</b>: DedeCMS</description></item>
        /// <item><description><b>3</b>: Discuz</description></item>
        /// <item><description><b>4</b>: phpCMS</description></item>
        /// <item><description><b>5</b>: ECShop</description></item>
        /// <item><description><b>6</b>: ShopEx</description></item>
        /// <item><description><b>7</b>: Drupal</description></item>
        /// <item><description><b>8</b>: Joomla</description></item>
        /// <item><description><b>9</b>: MetInfo</description></item>
        /// <item><description><b>10</b>: Struts2</description></item>
        /// <item><description><b>11</b>: SpringBoot</description></item>
        /// <item><description><b>12</b>: JBoss</description></item>
        /// <item><description><b>13</b>: WebLogic</description></item>
        /// <item><description><b>14</b>: WebSphere</description></item>
        /// <item><description><b>15</b>: Tomcat</description></item>
        /// <item><description><b>16</b>: ES</description></item>
        /// <item><description><b>17</b>: ThinkPHP</description></item>
        /// <item><description><b>18</b>: Fastjson</description></item>
        /// <item><description><b>19</b>: ImageMagick</description></item>
        /// <item><description><b>20</b>: PHPWind</description></item>
        /// <item><description><b>21</b>: PHPAdmin</description></item>
        /// <item><description><b>99</b>: other</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("ApplicationType")]
        [Validation(Required=false)]
        public int? ApplicationType { get; set; }

        /// <summary>
        /// <para>CVE ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>CVE-*-*5</para>
        /// </summary>
        [NameInMap("CveIdKey")]
        [Validation(Required=false)]
        public string CveIdKey { get; set; }

        /// <summary>
        /// <para>Instance ID of the Web Application Firewall (WAF) instance.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/433756.html">DescribeInstance</a> operation to query instance ID of the WAF instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf-cn-*</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The language of the rule name. Valid values:</para>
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
        /// <para>The page number. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page during paging for a paged query. Default value: <b>10</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The protection type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>11</b>: SQL injection      </description></item>
        /// <item><description><b>12</b>: cross-site scripting (XSS)              </description></item>
        /// <item><description><b>13</b>: code execute    </description></item>
        /// <item><description><b>14</b>: CRLF      </description></item>
        /// <item><description><b>15</b>: local file inclusion (LFI) </description></item>
        /// <item><description><b>16</b>: remote file inclusion (RFI)</description></item>
        /// <item><description><b>17</b>: webshell             </description></item>
        /// <item><description><b>19</b>: cross-site request forgery            </description></item>
        /// <item><description><b>20</b>: other               </description></item>
        /// <item><description><b>21</b>: SEMA</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>11</para>
        /// </summary>
        [NameInMap("ProtectionType")]
        [Validation(Required=false)]
        public int? ProtectionType { get; set; }

        /// <summary>
        /// <para>The region ID. Valid values: </para>
        /// <list type="bullet">
        /// <item><description><b>cn</b>: Chinese mainland (default)</description></item>
        /// <item><description><b>cn-hongkong</b>: outside the Chinese mainland</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The region where the WAF instance resides. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>cn-hangzhou</b>: Chinese mainland</para>
        /// </description></item>
        /// <item><description><para><b>ap-southeast-1</b>: outside the Chinese mainland</para>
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
        /// <para>The ID of the resource group to which the WAF instance belongs in Resource Management. Default value: empty, which indicates the default resource group.</para>
        /// <para>For more information about resource groups, see <a href="https://help.aliyun.com/document_detail/94485.html">Create a resource group</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-*</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The risk level of the check item to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: high risk</description></item>
        /// <item><description><b>1</b>: medium risk</description></item>
        /// <item><description><b>2</b>: low risk</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("RiskLevel")]
        [Validation(Required=false)]
        public int? RiskLevel { get; set; }

        /// <summary>
        /// <para>The ID of the regular expression rule group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1012</para>
        /// </summary>
        [NameInMap("RuleGroupId")]
        [Validation(Required=false)]
        public long? RuleGroupId { get; set; }

        /// <summary>
        /// <para>The ID of the rule. Fuzzy search is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1131*0</para>
        /// </summary>
        [NameInMap("RuleIdKey")]
        [Validation(Required=false)]
        public string RuleIdKey { get; set; }

        /// <summary>
        /// <para>The source IP address of the request. You do not need to specify this parameter. The system automatically obtains the value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>42.84.<em>.</em></para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

    }

}
