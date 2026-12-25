// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeCloudVendorProductTemplateConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The template configurations. This parameter is a JSON struct that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>vendors</b>: The collection of vendor template configurations.<list type="bullet">
        /// <item><description><b>vendorType</b>: The vendor ID. The value is <b>100</b> for <b>CHAITIN</b>, <b>101</b> for <b>FORTINET</b>, and <b>102</b> for <b>THREATBOOK</b>.</description></item>
        /// <item><description><b>vendor</b>: The vendor. Valid values: <b>CHAITIN</b>, <b>FORTINET</b>, and <b>THREATBOOK</b>.</description></item>
        /// <item><description><b>displayName</b>: The display name. Valid values: <b>Chaitin</b>, <b>Fortinet</b>, and <b>Threatbook</b>.</description></item>
        /// <item><description><b>products</b>: The list of template configurations. This parameter is a JSON struct that contains the following fields:<list type="bullet">
        /// <item><description><b>product</b>: The product code. The value is <b>webFirewall</b> when <b>vendor</b> is <b>CHAITIN</b>, <b>fortigate</b> when <b>vendor</b> is <b>FORTINET</b>, and <b>threatIntelligence</b> when <b>vendor</b> is <b>THREATBOOK</b>.</description></item>
        /// <item><description><b>displayName</b>: The product display name. The value is <b>WAF</b> when <b>vendor</b> is <b>CHAITIN</b>, <b>FortiGate Firewall</b> when <b>vendor</b> is <b>FORTINET</b>, and <b>Threat Intelligence API</b> when <b>vendor</b> is <b>THREATBOOK</b>.</description></item>
        /// <item><description><b>description</b>: The URL of the technical support documentation for the product.</description></item>
        /// <item><description><b>backendConfig</b>: The list of API field mapping rules. This parameter is a JSON struct that contains the following fields:<list type="bullet">
        /// <item><description><b>apiParams</b>: The API field mapping rules. This parameter is a map structure where the key is the backend field mapping key submitted. The value is a JSON struct that contains the following fields:<list type="bullet">
        /// <item><description><b>field</b>: The property key.</description></item>
        /// <item><description><b>format</b>: The type of the property value. Valid values: <b>text</b> and <b>json</b>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>fields</b>: The fields to be populated in the template. This parameter is a JSON struct that contains the following fields:<list type="bullet">
        /// <item><description><b>displayName</b>: The display name of the field.<list type="bullet">
        /// <item><description><b>editable</b>: Specifies whether the field can be modified. Valid values: <b>true</b> and <b>false</b>. A value of <b>true</b> indicates that the field can be modified, and a value of <b>false</b> indicates that the field cannot be modified.</description></item>
        /// <item><description><b>fieldType</b>: The type of the field value. Valid values: <b>text</b> and <b>password</b>.</description></item>
        /// <item><description><b>required</b>: Specifies whether the field is required. Valid values: <b>true</b> and <b>false</b>. A value of <b>true</b> indicates that the field is required, and a value of <b>false</b> indicates that the field is optional.</description></item>
        /// <item><description><b>fieldId</b>: The field key.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;vendors&quot;:[{&quot;vendorType&quot;:100,&quot;vendor&quot;:&quot;CHAITIN&quot;,&quot;displayName&quot;:&quot;Chaitin&quot;,&quot;products&quot;:[{&quot;product&quot;:&quot;webFirewall&quot;,&quot;displayName&quot;:&quot;WAF&quot;,&quot;backendConfig&quot;:{&quot;apiParams&quot;:{&quot;SecretKey&quot;:{&quot;field&quot;:&quot;apiToken&quot;,&quot;format&quot;:&quot;text&quot;},&quot;SecretId&quot;:{&quot;field&quot;:&quot;endpoint&quot;,&quot;format&quot;:&quot;text&quot;},&quot;Vendor&quot;:{&quot;field&quot;:&quot;vendor&quot;,&quot;format&quot;:&quot;text&quot;},&quot;CtdrCloudUserId&quot;:{&quot;field&quot;:&quot;ctdrCloudUserId&quot;,&quot;format&quot;:&quot;text&quot;},&quot;ExtendInfo&quot;:{&quot;format&quot;:&quot;json&quot;,&quot;fields&quot;:[&quot;product&quot;,&quot;remark&quot;]}}},&quot;description&quot;:&quot;<a href="https://docs.waf-ce.chaitin.cn/%E6%9B%B4%E5%A4%9A%E6%8A%80%E6%9C%AF%E6%96%87%E6%A1%A3/OPENAPI%5C%22,%5C%22fields%5C%22:%5B%7B%5C%22displayName%5C%22:%5C%22Endpoint%5C%22,%5C%22fieldType%5C%22:%5C%22text%5C%22,%5C%22prompt%5C%22:%5C%22Enter">https://docs.waf-ce.chaitin.cn/%E6%9B%B4%E5%A4%9A%E6%8A%80%E6%9C%AF%E6%96%87%E6%A1%A3/OPENAPI\&quot;,\&quot;fields\&quot;:[{\&quot;displayName\&quot;:\&quot;Endpoint\&quot;,\&quot;fieldType\&quot;:\&quot;text\&quot;,\&quot;prompt\&quot;:\&quot;Enter</a> an endpoint that is in the IP address:Port number format.&quot;,&quot;required&quot;:true,&quot;fieldId&quot;:&quot;endpoint&quot;},{&quot;displayName&quot;:&quot;API Token&quot;,&quot;fieldType&quot;:&quot;password&quot;,&quot;required&quot;:true,&quot;fieldId&quot;:&quot;apiToken&quot;},{&quot;displayName&quot;:&quot;‌Device Name‌ (The cloud_user_id field in the device connection logs will uniquely identify the device)&quot;,&quot;fieldType&quot;:&quot;text&quot;,&quot;required&quot;:true,&quot;fieldId&quot;:&quot;ctdrCloudUserId&quot;},{&quot;displayName&quot;:&quot;Remark&quot;,&quot;fieldType&quot;:&quot;text&quot;,&quot;required&quot;:false,&quot;fieldId&quot;:&quot;remark&quot;}]}]}]}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public string Data { get; set; }

        /// <summary>
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CD380235-A0B8-540D-A0D5-D6288446****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
