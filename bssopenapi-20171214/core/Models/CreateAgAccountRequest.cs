// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20171214.Models
{
    public class CreateAgAccountRequest : TeaModel {
        /// <summary>
        /// <para>The attribute of the new account. To view the attribute, click Account Attribute in the top menu bar of the console to go to the <b>Security Settings</b> page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AccountAttr")]
        [Validation(Required=false)]
        public string AccountAttr { get; set; }

        /// <summary>
        /// <para>The city name in English.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Beijing</para>
        /// </summary>
        [NameInMap("CityName")]
        [Validation(Required=false)]
        public string CityName { get; set; }

        /// <summary>
        /// <para>The enterprise name, which corresponds to the unified social credit code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud Test Co., Ltd</para>
        /// </summary>
        [NameInMap("EnterpriseName")]
        [Validation(Required=false)]
        public string EnterpriseName { get; set; }

        /// <summary>
        /// <para>The name of the first-level category.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Zhicheng</para>
        /// </summary>
        [NameInMap("FirstName")]
        [Validation(Required=false)]
        public string FirstName { get; set; }

        /// <summary>
        /// <para>The last name of the user.</para>
        /// <para>Maximum length: 64 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Wu</para>
        /// </summary>
        [NameInMap("LastName")]
        [Validation(Required=false)]
        public string LastName { get; set; }

        /// <summary>
        /// <para>The logon email address.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>email</para>
        /// </summary>
        [NameInMap("LoginEmail")]
        [Validation(Required=false)]
        public string LoginEmail { get; set; }

        /// <summary>
        /// <para>The country code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CN</para>
        /// </summary>
        [NameInMap("NationCode")]
        [Validation(Required=false)]
        public string NationCode { get; set; }

        /// <summary>
        /// <para>The postal code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>350000</para>
        /// </summary>
        [NameInMap("Postcode")]
        [Validation(Required=false)]
        public string Postcode { get; set; }

        /// <summary>
        /// <para>The province name. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Beijing</para>
        /// </summary>
        [NameInMap("ProvinceName")]
        [Validation(Required=false)]
        public string ProvinceName { get; set; }

    }

}
