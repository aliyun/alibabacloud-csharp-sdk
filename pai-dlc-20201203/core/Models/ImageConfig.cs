// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class ImageConfig : TeaModel {
        /// <summary>
        /// <para>The image repository authentication information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>YWxpeXVuMUBhbGl5dW4uY29tOnBhJnNzOndvci5k==</para>
        /// </summary>
        [NameInMap("Auth")]
        [Validation(Required=false)]
        public string Auth { get; set; }

        /// <summary>
        /// <para>The image repository address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>docker****registry.com</para>
        /// </summary>
        [NameInMap("DockerRegistry")]
        [Validation(Required=false)]
        public string DockerRegistry { get; set; }

        /// <summary>
        /// <para>The image pull policy for the main container. If not specified, the system default policy (usually Always) is used. Valid values: Always, Never, IfNotPresent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Always</para>
        /// </summary>
        [NameInMap("ImagePullPolicy")]
        [Validation(Required=false)]
        public string ImagePullPolicy { get; set; }

        /// <summary>
        /// <para>The image repository password.</para>
        /// 
        /// <b>Example:</b>
        /// <para>password</para>
        /// </summary>
        [NameInMap("Password")]
        [Validation(Required=false)]
        public string Password { get; set; }

        /// <summary>
        /// <para>The image repository username.</para>
        /// 
        /// <b>Example:</b>
        /// <para>username</para>
        /// </summary>
        [NameInMap("Username")]
        [Validation(Required=false)]
        public string Username { get; set; }

    }

}
