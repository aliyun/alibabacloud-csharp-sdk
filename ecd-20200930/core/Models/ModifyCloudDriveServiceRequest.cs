// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class ModifyCloudDriveServiceRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to allow users to log on to the cloud disk by using a software client.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ON</para>
        /// </summary>
        [NameInMap("AllowClientDisplay")]
        [Validation(Required=false)]
        public string AllowClientDisplay { get; set; }

        /// <summary>
        /// <para>Specifies whether to automatically create a personal space for a cloud disk user after the user is successfully added in user management.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ON</para>
        /// </summary>
        [NameInMap("AutoCreateUserEnable")]
        [Validation(Required=false)]
        public string AutoCreateUserEnable { get; set; }

        /// <summary>
        /// <para>The maximum personal space capacity for a user during the automatic creation of a cloud disk user, in bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>536870912</para>
        /// </summary>
        [NameInMap("AutoCreateUserMaxSize")]
        [Validation(Required=false)]
        public long? AutoCreateUserMaxSize { get; set; }

        /// <summary>
        /// <para>The ID of the Wuying cloud disk.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou+cds-346063****</para>
        /// </summary>
        [NameInMap("CdsId")]
        [Validation(Required=false)]
        public string CdsId { get; set; }

        /// <summary>
        /// <para>The name of the Wuying cloud disk.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Wuying cloud disk</para>
        /// </summary>
        [NameInMap("CdsName")]
        [Validation(Required=false)]
        public string CdsName { get; set; }

        /// <summary>
        /// <para>The maximum storage capacity of the cloud disk, in bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>536870912000</para>
        /// </summary>
        [NameInMap("MaxSize")]
        [Validation(Required=false)]
        public long? MaxSize { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
