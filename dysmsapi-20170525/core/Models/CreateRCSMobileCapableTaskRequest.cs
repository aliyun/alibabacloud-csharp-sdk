// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class CreateRCSMobileCapableTaskRequest : TeaModel {
        /// <summary>
        /// <para>The TXT file containing the mobile phone numbers to be queried. You must commit the TXT file by using Base64 encoding. Only 11-digit mobile phone numbers without area codes are supported. The file must not contain a header, and each line must contain only one mobile phone number. A single file can contain up to 100,000 mobile phone numbers.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MTg4********************DIKMTg4NjgxMDAwMDM=</para>
        /// </summary>
        [NameInMap("PhoneNumbersFile")]
        [Validation(Required=false)]
        public string PhoneNumbersFile { get; set; }

        /// <summary>
        /// <para>The name of the SMS signature.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud 5G Message</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The template code.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RCS_SMS_100***52</para>
        /// </summary>
        [NameInMap("TemplateCode")]
        [Validation(Required=false)]
        public string TemplateCode { get; set; }

    }

}
