// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_user20210308.Models
{
    public class FileImportUsersRequest : TeaModel {
        /// <summary>
        /// <para>The automatic lock time of the convenience account, in the YYYY-MM-DD HH:mm:ss format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2027-12-31 18:00:00</para>
        /// </summary>
        [NameInMap("AutoLockTime")]
        [Validation(Required=false)]
        public string AutoLockTime { get; set; }

        /// <summary>
        /// <para>The channel.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ENTERPRISE</para>
        /// </summary>
        [NameInMap("BusinessChannel")]
        [Validation(Required=false)]
        public string BusinessChannel { get; set; }

        /// <summary>
        /// <para>The object key of the user file to import in OSS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>import_user_file_folder/1234567890123456/00000000-0000-4000-8000-000000000001_example-users.xlsx</para>
        /// </summary>
        [NameInMap("FilePath")]
        [Validation(Required=false)]
        public string FilePath { get; set; }

        /// <summary>
        /// <para>Specifies whether to set the imported account as the local administrator of the cloud desktop.</para>
        /// </summary>
        [NameInMap("IsLocalAdmin")]
        [Validation(Required=false)]
        public bool? IsLocalAdmin { get; set; }

        /// <summary>
        /// <para>The activation type of the convenience account to import.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Normal</para>
        /// </summary>
        [NameInMap("OwnerType")]
        [Validation(Required=false)]
        public string OwnerType { get; set; }

        /// <summary>
        /// <para>The password validity period of the imported account, in days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("PasswordExpireDays")]
        [Validation(Required=false)]
        public int? PasswordExpireDays { get; set; }

    }

}
