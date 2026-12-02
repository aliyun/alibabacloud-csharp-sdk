// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class CreateCardSmsTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The manufacturers to which the template is submitted. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>HuaWei</b>: Huawei.</description></item>
        /// <item><description><b>XiaoMi</b>: Xiaomi.</description></item>
        /// <item><description><b>OPPO</b>: OPPO.</description></item>
        /// <item><description><b>VIVO</b>: VIVO.</description></item>
        /// <item><description><b>MEIZU</b>: Meizu.</description></item>
        /// <item><description><b>HONOR</b>: Honor.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If this parameter is not specified, the system automatically matches the mobile phone manufacturers that support the template.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;HuaWei&quot;,&quot;XiaoMi&quot;]</para>
        /// </summary>
        [NameInMap("Factorys")]
        [Validation(Required=false)]
        public string Factorys { get; set; }

        /// <summary>
        /// <para>The description of the uploaded template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Image-text template.</para>
        /// </summary>
        [NameInMap("Memo")]
        [Validation(Required=false)]
        public string Memo { get; set; }

        /// <summary>
        /// <para>The content of the card SMS template.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>For descriptions of fields such as Template, ExtendInfo, TemplateContent, TmpCard, and Action, see <a href="https://help.aliyun.com/document_detail/434929.html">Card SMS template parameter field descriptions</a>.</description></item>
        /// <item><description>The content structure varies depending on the type of card SMS template. For more information, see <a href="https://help.aliyun.com/document_detail/435361.html">Card SMS template examples</a>.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///        &quot;extendInfo&quot;:{
        ///               &quot;scene&quot;:&quot;HMOVM image-text&quot;,
        ///               &quot;purpose&quot;:&quot;2&quot;,
        ///               &quot;userExt&quot;:{
        ///                      &quot;outId&quot;:&quot;1234554321&quot;
        ///               }
        ///        },
        ///        &quot;templateContent&quot;:{
        ///               &quot;pages&quot;:[
        ///                      {
        /// &quot;tmpCards&quot;:[
        ///                                    {
        ///                                           &quot;type&quot;:&quot;IMAGE&quot;,
        ///                                           &quot;srcType&quot;:1,
        ///                                           &quot;src&quot;:&quot;28755&quot;,
        ///                                           &quot;actionType&quot;:&quot;OPEN_APP&quot;,
        ///                                           &quot;action&quot;:{
        ///                                                  &quot;target&quot;:&quot;<a href="https://s.tb.cn/c.KxzZ">https://s.tb.cn/c.KxzZ</a>&quot;,
        ///                                                  &quot;merchantName&quot;:&quot;Test-Image-text template&quot;,
        ///                                                  &quot;packageName&quot;:[
        ///                                                         &quot;com.taobao.taobao&quot;],
        ///                                                  &quot;floorUrl&quot;:&quot;<a href="https://s.tb.cn/c.KxzZ">https://s.tb.cn/c.KxzZ</a>&quot;
        ///                                           },
        ///                                           &quot;positionNumber&quot;:1
        ///                                    },
        ///                                    {
        ///                                           &quot;type&quot;:&quot;TEXT&quot;,
        ///                                           &quot;content&quot;:&quot;Test- BENZ AMG 2020 Test Drive Invitation&quot;,
        ///                                           &quot;isTextTitle&quot;:true,
        ///                                           &quot;positionNumber&quot;:2
        ///                                    },
        ///                                    {
        ///                                           &quot;type&quot;:&quot;TEXT&quot;,
        ///                                           &quot;content&quot;:&quot;Test-Mercedes-Benz, innovation and passion never die. As an automobile XXXX&quot;,
        ///                                           &quot;isTextTitle&quot;:false,
        ///                                           &quot;positionNumber&quot;:3
        ///                                    },
        ///                                    {
        ///                                           &quot;type&quot;:&quot;BUTTON&quot;,
        ///                                           &quot;content&quot;:&quot;Book a test drive&quot;,
        ///                                           &quot;actionType&quot;:&quot;OPEN_BROWSER&quot;,
        ///                                           &quot;action&quot;:{
        ///                                                  &quot;target&quot;:&quot;<a href="https://www.mercedes-benz.com.cn">https://www.mercedes-benz.com.cn</a>&quot;,
        ///                                                  &quot;merchantName&quot;:&quot;Test-Redirecting to Mercedes-Benz&quot;
        /// },
        ///                                           &quot;positionNumber&quot;:4
        ///                                    }]
        ///                      }]
        ///        },
        ///        &quot;cardSignName&quot;:&quot;Alibaba Cloud&quot;,
        ///        &quot;cardType&quot;:5,
        ///        &quot;companyName&quot;: &quot;Company name&quot;
        /// }</para>
        /// </summary>
        [NameInMap("Template")]
        [Validation(Required=false)]
        public Dictionary<string, object> Template { get; set; }

        /// <summary>
        /// <para>The name of the card SMS template.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud image-text template.</para>
        /// </summary>
        [NameInMap("TemplateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

    }

}
